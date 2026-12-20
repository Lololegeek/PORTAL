using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types.Enums;

/// <summary>Provides the constants of Garry's Mod, such as <c>ACT_IDLE</c>, <c>KEY_A</c> or <c>FCVAR_ARCHIVE</c>.</summary>
/// <param name="realm">The side scripts run on.</param>
public sealed class EnumLibrary(ScriptRealm realm) : ILuaLibrary
{
    private const string ResourceName = "enums.txt";

    private static readonly Lazy<IReadOnlyList<Constant>> _constants = new(Load);

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        foreach (var constant in _constants.Value)
        {
            if (constant.Realm is null || constant.Realm == realm)
            {
                GetTarget(context, constant.Library)(constant.Name, constant.Value);
            }
        }
    }

    /// <summary>Most constants are global variables. The others belong to a table, such as <c>COND.NEW_ENEMY</c>.</summary>
    private static Action<string, ScriptValue> GetTarget(ILuaExecutionContext context, string? library)
    {
        if (library is null)
        {
            return context.SetGlobal;
        }

        if (!context.GetGlobal(library).TryGetTable(out var table))
        {
            table = context.CreateTable();
            context.SetGlobal(library, ScriptValue.FromTable(table));
        }

        return (name, value) => table[ScriptValue.FromText(name)] = value;
    }

    private static List<Constant> Load()
    {
        using var stream = typeof(EnumLibrary).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"The embedded file '{ResourceName}' is missing.");
        using var reader = new StreamReader(stream);
        var constants = new List<Constant>();
        while (reader.ReadLine() is { } line)
        {
            if (line.Length > 0 && line[0] != '#')
            {
                constants.Add(Parse(line));
            }
        }

        return constants;
    }

    /// <summary>Reads a line: the name, the value, and the side when the other one lacks the constant.</summary>
    private static Constant Parse(string line)
    {
        var parts = line.Split(' ');
        var separator = parts[0].IndexOf('.', StringComparison.Ordinal);
        return new Constant(
            separator < 0 ? null : parts[0][..separator],
            parts[0][(separator + 1)..],
            ScriptValue.FromNumber(double.Parse(parts[1], CultureInfo.InvariantCulture)),
            parts.Length > 2 ? Enum.Parse<ScriptRealm>(parts[2]) : null);
    }

    private sealed record Constant(string? Library, string Name, ScriptValue Value, ScriptRealm? Realm);
}
