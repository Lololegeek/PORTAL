using System.Diagnostics.CodeAnalysis;
using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands.Variables;

/// <summary>The console variables of a server or a client. Names ignore case.</summary>
public sealed class ConsoleVariableTable
{
    private readonly Dictionary<string, ConsoleVariable> _variables = new(StringComparer.OrdinalIgnoreCase);
    private readonly EngineEvents _events;

    internal ConsoleVariableTable(EngineEvents events)
    {
        _events = events;
        Reset();
    }

    /// <summary>Finds a variable.</summary>
    /// <param name="name">The name.</param>
    /// <param name="variable">The variable, or <see langword="null"/>.</param>
    public bool TryGet(string name, [NotNullWhen(true)] out ConsoleVariable? variable) =>
        _variables.TryGetValue(name, out variable);

    /// <summary>Changes a variable within its limits and calls the functions that watch it. The runtime must execute.</summary>
    /// <param name="variable">The variable.</param>
    /// <param name="value">The new value.</param>
    public void Set(ConsoleVariable variable, string value)
    {
        ArgumentNullException.ThrowIfNull(variable);
        ArgumentNullException.ThrowIfNull(value);
        var previous = variable.Value;
        variable.Value = variable.Clamp(value);
        if (variable.Value != previous)
        {
            _events.CallLibrary(
                "cvars",
                "OnConVarChanged",
                ScriptValue.FromText(variable.Name),
                ScriptValue.FromText(previous),
                ScriptValue.FromText(variable.Value));
        }
    }

    /// <summary>Adds a variable, unless its name is taken.</summary>
    /// <returns>The variable that has this name.</returns>
    internal ConsoleVariable GetOrAdd(ConsoleVariable variable)
    {
        if (_variables.TryGetValue(variable.Name, out var existing))
        {
            return existing;
        }

        variable.Value = variable.Clamp(variable.Value);
        _variables.Add(variable.Name, variable);
        return variable;
    }

    internal void Reset()
    {
        _variables.Clear();
        foreach (var (name, value) in EngineVariables.Defaults)
        {
            _variables.Add(name, new ConsoleVariable(name, value));
        }
    }
}
