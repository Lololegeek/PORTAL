using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua.Engine;

namespace Portal.Runtime.Lua;

/// <summary>A managed Lua runtime with execution limits.</summary>
internal sealed class LuaRuntime : ILuaRuntime
{
    private readonly LuaRuntimeOptions _options;
    private readonly List<LuaScript> _scripts = [];
    private LuaSession _session;

    public LuaRuntime(LuaRuntimeOptions options)
    {
        _options = options;
        _session = CreateSession();
    }

    public LuaRuntimeState State { get; private set; } = LuaRuntimeState.Ready;

    public IReadOnlyCollection<ILuaScript> Scripts => _scripts.AsReadOnly();

    public ILuaScript LoadScript(string name, string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(source);
        EnsureReady();

        var script = new LuaScript(this, name, _session.Compile(name, source));
        _scripts.Add(script);
        return script;
    }

    public LuaExecutionResult Execute(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return Execute(null, () =>
        {
            action();
            return [];
        });
    }

    public void Reset()
    {
        ObjectDisposedException.ThrowIf(State == LuaRuntimeState.Disposed, this);
        EnsureNotExecuting();
        ReleaseSession();
        _session = CreateSession();
        State = LuaRuntimeState.Ready;
    }

    public void Dispose()
    {
        if (State == LuaRuntimeState.Disposed)
        {
            return;
        }

        EnsureNotExecuting();
        ReleaseSession();
        State = LuaRuntimeState.Disposed;
    }

    internal LuaExecutionResult Execute(LuaScript? script, Func<ScriptValue[]> action)
    {
        EnsureReady();
        State = LuaRuntimeState.Executing;

        // A host bug escaping the session leaves the Lua state unknown, so assume the worst until it returns.
        var nextState = LuaRuntimeState.Faulted;
        try
        {
            var result = _session.Execute(script, action);
            if (result.Status != LuaExecutionStatus.LimitExceeded)
            {
                nextState = LuaRuntimeState.Ready;
            }

            return result;
        }
        finally
        {
            State = nextState;
        }
    }

    internal void Unload(LuaScript script)
    {
        EnsureNotExecuting();
        _scripts.Remove(script);
        foreach (var library in _options.Libraries)
        {
            library.OnScriptUnloaded(script);
        }
    }

    private LuaSession CreateSession()
    {
        var session = new LuaSession(_options.Limits, _options.SourceTransformer);
        foreach (var library in _options.Libraries)
        {
            library.Install(session);
        }

        return session;
    }

    private void ReleaseSession()
    {
        foreach (var script in _scripts)
        {
            script.Invalidate();
        }

        _scripts.Clear();
        _session.Dispose();
    }

    private void EnsureReady()
    {
        ObjectDisposedException.ThrowIf(State == LuaRuntimeState.Disposed, this);
        EnsureNotExecuting();
        if (State == LuaRuntimeState.Faulted)
        {
            throw new InvalidOperationException(
                "The previous execution was interrupted. Reset the runtime before using it again.");
        }
    }

    private void EnsureNotExecuting()
    {
        if (State == LuaRuntimeState.Executing)
        {
            throw new InvalidOperationException("The runtime is executing.");
        }
    }
}
