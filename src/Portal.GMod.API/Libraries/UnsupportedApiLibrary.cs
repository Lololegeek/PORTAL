using Portal.GMod.API.Catalog;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>
/// Makes known but unimplemented functions raise an explicit compatibility error. An entry named <c>library.*</c>
/// stands for a whole library: reading any of its members raises the error.
/// </summary>
internal sealed class UnsupportedApiLibrary(
    ApiCatalog catalog,
    MetaTableRegistry metaTables,
    ScriptRealm realm) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        foreach (var entry in catalog.Entries.Where(entry => !entry.IsAvailable && entry.ExistsOn(realm)))
        {
            var reason = entry.RequiresEngine ? " (it needs a game engine adapter)" : string.Empty;
            var message = $"Garry's Mod API '{entry.Name}' is not implemented by PORTAL{reason}";
            HostFunction fail = _ => throw new LuaExecutionException(LuaErrorKind.UnsupportedApi, message);
            if (entry.Name.EndsWith(".*", StringComparison.Ordinal))
            {
                InstallLibrary(context, entry.Name[..^2], reason);
            }
            else if (entry.Name.Split(':') is [var typeName, var method])
            {
                RegisterMethod(context, typeName, method, fail);
            }
            else
            {
                context.Register(entry.Name, fail);
            }
        }
    }

    /// <summary>Makes a library whose members raise the error, unless something already provides the library.</summary>
    private static void InstallLibrary(ILuaExecutionContext context, string name, string reason)
    {
        if (!context.GetGlobal(name).IsNil)
        {
            return;
        }

        var library = context.CreateTable();
        var metatable = context.CreateTable();
        metatable[ScriptValue.FromText("__index")] = ScriptValue.FromFunction(context.CreateFunction("__index", arguments =>
            throw new LuaExecutionException(
                LuaErrorKind.UnsupportedApi,
                $"Garry's Mod API '{name}.{LuaText.Decode(arguments.GetString(1))}' is not implemented by PORTAL{reason}")));
        if (!context.GetGlobal("setmetatable").TryGetFunction(out var setMetatable))
        {
            throw new InvalidOperationException("The runtime does not provide setmetatable.");
        }

        setMetatable.Invoke(ScriptValue.FromTable(library), ScriptValue.FromTable(metatable));
        context.SetGlobal(name, ScriptValue.FromTable(library));
    }

    /// <summary>Adds a method to a type. The methods of types that do not exist yet cannot be called anyway.</summary>
    private void RegisterMethod(ILuaExecutionContext context, string typeName, string method, HostFunction function)
    {
        if (metaTables.TryGet(typeName, out var table))
        {
            table[ScriptValue.FromText(method)] = ScriptValue.FromFunction(context.CreateFunction(method, function));
        }
    }
}
