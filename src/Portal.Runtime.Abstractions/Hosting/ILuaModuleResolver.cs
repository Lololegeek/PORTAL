namespace Portal.Runtime.Abstractions;

/// <summary>Finds the source of Lua files requested by scripts.</summary>
public interface ILuaModuleResolver
{
    /// <summary>Resolves a requested path.</summary>
    /// <param name="requestedPath">The path written in the script.</param>
    /// <param name="requestingModule">The name of the file making the request, when known.</param>
    /// <returns>The module, or <see langword="null"/> when it does not exist or may not be read.</returns>
    LuaModuleSource? Resolve(string requestedPath, string? requestingModule);
}
