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
        "module.lua",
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
        "util.lua",
        "assets.lua",
        "physenv.lua",
        "list.lua",
        "baseclass.lua",
    ];

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        EmbeddedScripts.Run(context, typeof(ScriptLibrary).Assembly, _scripts);
    }
}
