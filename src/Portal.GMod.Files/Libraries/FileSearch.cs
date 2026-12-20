using System.IO.Enumeration;
using Portal.GMod.Files.Mounts;
using Portal.GMod.Files.Paths;

namespace Portal.GMod.Files.Libraries;

/// <summary>Lists the entries of one directory that match a pattern, as <c>file.Find</c> does.</summary>
internal static class FileSearch
{
    /// <summary>Runs a search.</summary>
    /// <param name="mount">The mount to search.</param>
    /// <param name="pattern">A path whose last name can contain <c>*</c> and <c>?</c>.</param>
    /// <param name="sorting">The order: <c>nameasc</c>, <c>namedesc</c>, <c>dateasc</c> or <c>datedesc</c>.</param>
    /// <returns>The files and the directories, in the same order.</returns>
    public static IEnumerable<FileEntry> Run(IFileMount mount, string pattern, string sorting)
    {
        var separator = pattern.LastIndexOfAny(['/', '\\']) + 1;
        if (FilePath.Normalize(pattern[..separator]) is not { } directory)
        {
            return [];
        }

        // As on Windows, *.* also matches names without a dot.
        var name = pattern[separator..] == "*.*" ? "*" : pattern[separator..];
        var matches = mount.List(directory)
            .Where(entry => FileSystemName.MatchesSimpleExpression(name, entry.Name))
            .OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase);
        return sorting switch
        {
            "namedesc" => matches.Reverse(),
            "dateasc" => matches.OrderBy(entry => entry.Modified),
            "datedesc" => matches.OrderByDescending(entry => entry.Modified),
            _ => matches,
        };
    }
}
