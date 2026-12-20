using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>The Lua files of a server. Paths use forward slashes and start below <c>lua/</c> or <c>gamemodes/</c>.</summary>
public interface IScriptFiles
{
    /// <summary>Whether a file exists.</summary>
    /// <param name="path">The path.</param>
    bool Exists(string path);

    /// <summary>Lists the names of the files of a directory, in alphabetical order.</summary>
    /// <param name="directory">The path of the directory, which does not have to exist.</param>
    IReadOnlyList<string> ListFiles(string directory);

    /// <summary>Lists the names of the directories of a directory, in alphabetical order.</summary>
    /// <param name="directory">The path of the directory, which does not have to exist.</param>
    IReadOnlyList<string> ListDirectories(string directory);

    /// <summary>Runs a file.</summary>
    /// <param name="context">The environment.</param>
    /// <param name="path">The path.</param>
    /// <exception cref="LuaExecutionException">The file does not exist or failed.</exception>
    void Run(ILuaExecutionContext context, string path);
}
