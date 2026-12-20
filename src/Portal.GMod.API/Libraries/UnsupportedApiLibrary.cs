using Portal.GMod.API.Catalog;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Makes known but unimplemented functions raise an explicit compatibility error.</summary>
internal sealed class UnsupportedApiLibrary(ApiCatalog catalog) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        foreach (var entry in catalog.Entries.Where(entry => !entry.IsAvailable))
        {
            var reason = entry.RequiresEngine ? " (it needs a game engine adapter)" : string.Empty;
            var message = $"Garry's Mod API '{entry.Name}' is not implemented by PORTAL{reason}";
            context.Register(entry.Name, _ => throw new LuaExecutionException(LuaErrorKind.UnsupportedApi, message));
        }
    }
}
