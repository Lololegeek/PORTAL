using Portal.Runtime.Abstractions;

namespace Portal.Core.Simulation;

/// <summary>Gathers the results of every execution of a server and its clients.</summary>
internal sealed class SimulationLog(LuaExecutionLimits limits)
{
    private readonly List<string> _output = [];
    private readonly List<LuaError> _nonFatalErrors = [];
    private IReadOnlyList<ScriptValue>? _returnValues;
    private LuaError? _error;
    private LuaExecutionStatus _status = LuaExecutionStatus.Completed;
    private TimeSpan _duration;
    private long _instructions;

    /// <summary>Whether nothing stopped the simulation.</summary>
    public bool CanContinue => _status == LuaExecutionStatus.Completed;

    /// <summary>Adds the result of an execution.</summary>
    /// <param name="result">The result.</param>
    /// <param name="clientName">The player whose client ran it. The errors of a client do not stop the server.</param>
    public void Add(LuaExecutionResult result, string? clientName = null)
    {
        _output.AddRange(result.Output.Select(line => clientName is null ? line : $"[{clientName}] {line}"));
        _nonFatalErrors.AddRange(result.NonFatalErrors.Select(Label));
        _returnValues ??= result.ReturnValues;
        _duration += result.Duration;
        _instructions += result.InstructionsCharged;
        if (result.Error is not { } error)
        {
            return;
        }

        if (clientName is not null && result.Status == LuaExecutionStatus.Failed)
        {
            _nonFatalErrors.Add(Label(error));
            return;
        }

        _status = result.Status;
        _error = Label(error);

        LuaError Label(LuaError source) =>
            clientName is null ? source : source with { Message = $"[{clientName}] {source.Message}" };
    }

    /// <summary>Adds a line about the simulation itself.</summary>
    /// <param name="message">The message.</param>
    public void Warn(string message) => _output.Add($"warning: {message}");

    /// <summary>Stops a simulation whose many short executions exceed the limits of a single one.</summary>
    public void CheckLimits()
    {
        if (!CanContinue)
        {
            return;
        }

        var exceeded = _duration > limits.MaxDuration ? "time"
            : _instructions > limits.MaxInstructions ? "instruction"
            : null;
        if (exceeded is not null)
        {
            _status = LuaExecutionStatus.LimitExceeded;
            _error = new LuaError(
                LuaErrorKind.LimitExceeded,
                $"the server and its clients exceeded the {exceeded} limit together");
        }
    }

    public LuaExecutionResult ToResult() => new()
    {
        Status = _status,
        Output = _output,
        Error = _error,
        NonFatalErrors = _nonFatalErrors,
        ReturnValues = _returnValues ?? [],
        Duration = _duration,
        InstructionsCharged = _instructions,
    };
}
