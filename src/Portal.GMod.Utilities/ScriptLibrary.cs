using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>
/// Provides the helpers that are simplest to express in GLua: types, tables, strings, numbers and colors.
/// Install it after the libraries it uses: metatables, <c>Vector</c>, <c>Angle</c>, the console and the clock.
/// </summary>
public sealed class ScriptLibrary : ILuaLibrary
{
    /// <summary>The embedded scripts, in dependency order.</summary>
    private static readonly string[] _scripts =
    [
        "types.lua",
        "math/numbers.lua",
        "math/angles.lua",
        "math/curves.lua",
        "math/ease.lua",
        "string/format.lua",
        "string/split.lua",
        "string/edit.lua",
        "string/paths.lua",
        "string/numbers.lua",
        "table/core.lua",
        "table/search.lua",
        "table/sort.lua",
        "table/iterators.lua",
        "color/color.lua",
        "color/spaces.lua",
        "color/adjust.lua",
        "table/convert.lua",
        "geometry.lua",
        "globals.lua",
    ];

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        foreach (var name in _scripts)
        {
            context.Compile($"[portal]/{name}", ReadScript(name)).Invoke();
        }
    }

    private static string ReadScript(string name)
    {
        var assembly = typeof(ScriptLibrary).Assembly;

        // MSBuild writes the directory separator of the machine that built the assembly.
        using var stream = assembly.GetManifestResourceStream(name)
            ?? assembly.GetManifestResourceStream(name.Replace('/', '\\'))
            ?? throw new InvalidOperationException($"The embedded script '{name}' is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
