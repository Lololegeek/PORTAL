using System.Collections.Frozen;

namespace Portal.GMod.Files.Paths;

/// <summary>The rules for the names scripts can create in the data directory.</summary>
internal static class DataFileName
{
    private const int MaxLength = 200;

    private static readonly FrozenSet<string> _extensions = new[]
    {
        ".txt", ".dat", ".json", ".xml", ".csv", ".dem", ".vcd", ".gma", ".mdl", ".phy", ".vvd", ".vtx", ".ani",
        ".vtf", ".vmt", ".png", ".jpg", ".jpeg", ".mp3", ".wav", ".ogg",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Names Windows reserves for devices, with any extension.</summary>
    private static readonly FrozenSet<string> _devices = new[]
    {
        "con", "prn", "aux", "nul",
        "com0", "com1", "com2", "com3", "com4", "com5", "com6", "com7", "com8", "com9",
        "lpt0", "lpt1", "lpt2", "lpt3", "lpt4", "lpt5", "lpt6", "lpt7", "lpt8", "lpt9",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Converts the path of a file to lower case.</summary>
    /// <returns>The path, or <see langword="null"/> when the name or its extension is not allowed.</returns>
    public static string? ForFile(string path) =>
        ForDirectory(path) is { } name && _extensions.Contains(Path.GetExtension(name)) ? name : null;

    /// <summary>Converts the path of a directory to lower case.</summary>
    /// <returns>The path, or <see langword="null"/> when the name is not allowed.</returns>
    public static string? ForDirectory(string path) =>
        FilePath.Normalize(path)?.ToLowerInvariant() is { Length: > 0 and <= MaxLength } name
        && FilePath.Split(name).All(IsAllowed)
            ? name
            : null;

    private static bool IsAllowed(string name) =>
        name.All(character => character is >= ' ' and <= '~' and not ('"' or '*' or '<' or '>' or '?' or '|'))
        && !name.Contains("  ", StringComparison.Ordinal)
        && name[^1] is not ('.' or ' ')
        && !_devices.Contains(name.Split('.')[0].TrimEnd());
}
