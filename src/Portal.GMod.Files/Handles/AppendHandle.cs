using System.Diagnostics.CodeAnalysis;
using Portal.GMod.Files.Mounts;

namespace Portal.GMod.Files.Handles;

/// <summary>A file open for appending. Everything is written at the end, wherever the position was moved.</summary>
/// <param name="path">The path given by the script.</param>
/// <param name="target">The path in the mount.</param>
/// <param name="mount">The mount that holds the file.</param>
/// <param name="size">The size of the file when it was opened.</param>
[SuppressMessage("Design", "CA1001", Justification = "A MemoryStream only holds managed memory.")]
internal sealed class AppendHandle(string path, string target, IWritableFileMount mount, long size) : FileHandle(path)
{
    private readonly MemoryStream _pending = new();
    private long _savedSize = size;
    private long _position = size;

    public override long Size => _savedSize + _pending.Length;

    public override long Position
    {
        get => _position;
        set => _position = Math.Clamp(value, 0, Size);
    }

    public override byte[]? Read(long length) => null;

    public override bool Write(ReadOnlySpan<byte> bytes)
    {
        _pending.Write(bytes);
        _position = Size;
        return true;
    }

    public override bool Commit()
    {
        var length = (int)_pending.Length;
        var isSaved = length == 0 || mount.Write(target, _pending.GetBuffer().AsSpan(0, length), append: true);
        _savedSize += isSaved ? length : 0;
        _pending.SetLength(0);
        Position = _position;
        return isSaved;
    }
}
