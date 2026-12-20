using System.Buffers;
using Portal.GMod.API.Modules;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>
/// Provides <c>require</c>, which runs the files of <c>lua/includes/modules</c> once. Install it after the libraries
/// that replace some of these files: they count as loaded.
/// </summary>
internal sealed class RequireLibrary(ILuaModuleResolver? resolver, FileTracker files) : ILuaLibrary
{
    private static readonly ScriptValue _loadedField = ScriptValue.FromText("loaded");
    private static readonly SearchValues<char> _nameCharacters =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-.");

    public void Install(ILuaExecutionContext context)
    {
        var loaded = GetTable(GetTable(context.GetGlobal("package"))[_loadedField]);
        foreach (var (name, value) in GetTable(context.GetGlobal("_G")).Entries.ToArray())
        {
            if (value.TryGetTable(out _))
            {
                loaded[name] = value;
            }
        }

        context.Register("require", arguments =>
        {
            var name = LuaText.Decode(arguments.GetString(0));
            var key = ScriptValue.FromText(name);
            if (!loaded[key].IsTruthy)
            {
                Load(context, name);
                if (loaded[key].IsNil)
                {
                    loaded[key] = ScriptValue.FromBoolean(true);
                }
            }

            return [];
        });
    }

    private void Load(ILuaExecutionContext context, string name)
    {
        var isValid = !name.AsSpan().ContainsAnyExcept(_nameCharacters);
        var module = (isValid ? resolver?.Resolve($"includes/modules/{name}.lua", null) : null)
            ?? throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                $"module '{name}' not found (PORTAL cannot load the binary modules of lua/bin)");
        files.Run(module.Name, context.Compile(module.Name, module.Source));
    }

    private static ILuaTable GetTable(ScriptValue value) => value.TryGetTable(out var table)
        ? table
        : throw new InvalidOperationException("Install 'require' after the script helpers.");
}
