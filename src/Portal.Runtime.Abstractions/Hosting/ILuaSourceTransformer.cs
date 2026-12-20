namespace Portal.Runtime.Abstractions;

/// <summary>Rewrites source code before the engine compiles it, to support another Lua dialect.</summary>
public interface ILuaSourceTransformer
{
    /// <summary>Translates a file. Every construct must stay on its original line.</summary>
    /// <param name="name">The name used in error messages.</param>
    /// <param name="source">The source in the original dialect.</param>
    /// <returns>The source in the dialect of the engine.</returns>
    /// <exception cref="LuaExecutionException">The source cannot be translated.</exception>
    string Transform(string name, string source);
}
