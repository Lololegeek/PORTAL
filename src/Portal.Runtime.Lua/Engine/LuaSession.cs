using System.Diagnostics;
using Lua;
using Lua.Platforms;
using Lua.Runtime;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua.Limits;
using Portal.Runtime.Lua.Sandbox;

namespace Portal.Runtime.Lua.Engine;

/// <summary>One Lua state and everything attached to it. A reset replaces the whole session.</summary>
internal sealed class LuaSession : ILuaExecutionContext, IDisposable
{
    private readonly LuaExecutionLimits _limits;
    private readonly ILuaSourceTransformer? _sourceTransformer;
    private readonly LuaState _mainState;
    private readonly LuaValueConverter _values;
    private readonly List<LuaError> _nonFatalErrors = [];
    private LuaState _currentState;
    private ExecutionBudget? _budget;
    private OutputBuffer _output;
    private int _hostCallDepth;
    private bool _isInstalling;

    public LuaSession(LuaExecutionLimits limits, ILuaSourceTransformer? sourceTransformer)
    {
        _limits = limits;
        _sourceTransformer = sourceTransformer;
        _output = new OutputBuffer(limits.MaxOutputCharacters);
        _values = new LuaValueConverter(this);
        _mainState = LuaState.Create(CreatePlatform());
        _currentState = _mainState;

        StandardLibraryInstaller.Install(_mainState, this, limits);
        InstructionHook.Attach(_mainState, () => _budget);
    }

    public ILuaScript? CurrentScript { get; private set; }

    /// <summary>Installs trusted libraries. The limits for scripts do not apply, but a bug cannot hang the host.</summary>
    public void Install(IEnumerable<ILuaLibrary> libraries)
    {
        _isInstalling = true;
        _budget = new ExecutionBudget(LuaExecutionLimits.Default);
        try
        {
            foreach (var library in libraries)
            {
                library.Install(this);
            }
        }
        finally
        {
            _budget = null;
            _isInstalling = false;
        }
    }

    public LuaExecutionResult Execute(ILuaScript? script, Func<ScriptValue[]> action)
    {
        _output = new OutputBuffer(_limits.MaxOutputCharacters);
        _nonFatalErrors.Clear();
        var budget = _budget = new ExecutionBudget(_limits);
        var stopwatch = Stopwatch.StartNew();

        ScriptValue[] returnValues = [];
        LuaError? error = null;
        try
        {
            returnValues = RunAs(script, action);
            budget.Check();
        }
        catch (LuaExecutionException exception)
        {
            error = exception.Error;
        }
        catch (ExecutionLimitException exception)
        {
            error = exception.ToError();
        }
        finally
        {
            _budget = null;
        }

        return new LuaExecutionResult
        {
            Status = ToStatus(error),
            Output = _output.ToLines(),
            Error = error,
            NonFatalErrors = [.. _nonFatalErrors],
            ReturnValues = returnValues,
            Duration = stopwatch.Elapsed,
            InstructionsCharged = budget.InstructionsCharged,
        };
    }

    public ILuaTable CreateTable() => new LuaTableReference(new LuaTable(), _values);

    public ScriptValue CreateUserData(object value, ILuaTable metatable) => ScriptValue.FromUserData(
        new LuaUserDataReference(value, LuaValueConverter.ToEngine(ScriptValue.FromTable(metatable)).Read<LuaTable>()));

    public ILuaFunction CreateFunction(string name, HostFunction function) =>
        new LuaFunctionReference(CreateEngineFunction(name, function), this);

    public ILuaFunction Compile(string name, string source)
    {
        if (!_isInstalling && source.Length > _limits.MaxSourceLength)
        {
            throw new LuaExecutionException(new LuaError(
                LuaErrorKind.Syntax,
                $"{name}: source is longer than the limit of {_limits.MaxSourceLength} characters",
                name));
        }

        var engineSource = _sourceTransformer?.Transform(name, source) ?? source;
        try
        {
            // The engine encodes the source and the chunk name as byte strings itself.
            var closure = _mainState.Load(engineSource, "@" + name);
            var repaired = OpenVarArgRepair.Apply(closure.Proto);
            return new LuaFunctionReference(
                ReferenceEquals(repaired, closure.Proto) ? closure : new LuaClosure(_mainState, repaired),
                this);
        }
        catch (Exception exception) when (LuaErrorMapper.IsSyntaxError(exception))
        {
            throw new LuaExecutionException(LuaErrorMapper.MapSyntaxError(exception, name), exception);
        }
    }

    public ScriptValue GetGlobal(string name) => _values.ToScript(_mainState.Environment[LuaText.Encode(name)]);

    public void SetGlobal(string name, ScriptValue value) =>
        _mainState.Environment[LuaText.Encode(name)] = LuaValueConverter.ToEngine(value);

    public ScriptValue Index(ScriptValue target, string key) => Translate(() =>
        _values.ToScript(Complete(_currentState.GetTableAsync(LuaValueConverter.ToEngine(target), LuaText.Encode(key)))));

    public T RunAs<T>(ILuaScript? script, Func<T> action)
    {
        var previous = CurrentScript;
        CurrentScript = script;
        try
        {
            return action();
        }
        finally
        {
            CurrentScript = previous;
        }
    }

    public void Write(string text)
    {
        if (!_output.TryWrite(text))
        {
            RequireBudget().Exceed($"output limit of {_limits.MaxOutputCharacters} characters exceeded");
        }
    }

    public void ReportError(LuaError error) =>
        _nonFatalErrors.Add(LuaErrorMapper.WithPosition(_currentState, error));

    public void Charge(long instructions) => RequireBudget().Charge(instructions);

    public void Dispose() => _mainState.Dispose();

    internal ScriptValue[] Invoke(LuaFunction function, ScriptValue[] arguments)
    {
        RequireBudget().Check();
        if (_hostCallDepth >= _limits.MaxHostCallDepth)
        {
            throw new LuaExecutionException(LuaErrorKind.Runtime, "stack overflow (too many nested host calls)");
        }

        // A dedicated thread makes coroutine.yield fail with a Lua error here, instead of suspending host code.
        var caller = _currentState;
        var thread = caller.CreateThread();
        _currentState = thread;
        _hostCallDepth++;
        try
        {
            return Translate(() =>
            {
                var results = Complete(thread.CallAsync(function, Array.ConvertAll(arguments, LuaValueConverter.ToEngine)));
                return Array.ConvertAll(results, _values.ToScript);
            }, function);
        }
        finally
        {
            _hostCallDepth--;
            _currentState = caller;
        }
    }

    private static LuaPlatform CreatePlatform() =>
        new(new DeniedFileSystem(), new SandboxOsEnvironment(), new DeniedStandardIO(), TimeProvider.System)
        {
            StringMode = LuaStringMode.Bytes,
        };

    private static LuaExecutionStatus ToStatus(LuaError? error) => error?.Kind switch
    {
        null => LuaExecutionStatus.Completed,
        LuaErrorKind.LimitExceeded => LuaExecutionStatus.LimitExceeded,
        _ => LuaExecutionStatus.Failed,
    };

    private LuaFunction CreateEngineFunction(string name, HostFunction function) => new(name, (context, _) =>
    {
        var caller = _currentState;
        _currentState = context.State;
        try
        {
            var results = function(new HostCallArguments(name, _values.ToScript(context.Arguments)));
            return new(context.Return(Array.ConvertAll(results, LuaValueConverter.ToEngine)));
        }
        catch (LuaExecutionException exception)
        {
            throw LuaErrorMapper.ToEngineException(context.State, exception);
        }
        finally
        {
            _currentState = caller;
        }
    });

    /// <summary>Runs engine code and translates whatever it throws into PORTAL exceptions.</summary>
    /// <param name="action">The engine code.</param>
    /// <param name="function">The function it calls, if any.</param>
    private T Translate<T>(Func<T> action, LuaFunction? function = null)
    {
        try
        {
            return action();
        }
        catch (Exception exception) when (_budget?.Violation is not null)
        {
            throw new ExecutionLimitException(_budget.Violation, exception);
        }
        catch (Exception exception) when (exception is not LuaExecutionException)
        {
            throw new LuaExecutionException(LuaErrorMapper.MapRuntimeError(exception, function), exception);
        }
    }

    private ExecutionBudget RequireBudget() =>
        _budget ?? throw new InvalidOperationException("Lua code can only run inside an execution.");

    private static T Complete<T>(ValueTask<T> task) => task.IsCompleted
        ? task.GetAwaiter().GetResult()
        : throw new InvalidOperationException("The Lua engine suspended a call that must complete synchronously.");
}
