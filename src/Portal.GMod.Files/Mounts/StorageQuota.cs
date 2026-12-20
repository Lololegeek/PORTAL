namespace Portal.GMod.Files.Mounts;

/// <summary>Limits how much scripts can add to a mount.</summary>
/// <param name="capacity">The number of bytes that can be added, including <see cref="EntryCost"/> for each entry.</param>
internal sealed class StorageQuota(long capacity)
{
    /// <summary>What each file or directory costs besides its contents, so that empty ones are limited too.</summary>
    public const long EntryCost = 4096;

    private long _used;

    /// <summary>Whether something can grow by the given number of bytes.</summary>
    public bool Allows(long bytes) => bytes <= 0 || _used + bytes <= capacity;

    /// <summary>Records a change that was made. Freed space can be used again.</summary>
    public void Record(long bytes) => _used += bytes;
}
