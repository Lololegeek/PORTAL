namespace Portal.GMod.Files.Mounts;

/// <summary>A file or a directory of a mount.</summary>
/// <param name="Name">The name, without the directories above it.</param>
/// <param name="IsDirectory">Whether this is a directory.</param>
/// <param name="Size">The size in bytes. Directories have none.</param>
/// <param name="Modified">When the contents last changed.</param>
public sealed record FileEntry(string Name, bool IsDirectory, long Size, DateTimeOffset Modified);
