using System.Diagnostics.CodeAnalysis;
using Portal.GMod.Files.Mounts;

namespace Portal.GMod.Files.Handles;

/// <summary>A file open for writing. Opening it has already emptied the file.</summary>
/// <param name="path">The path given by the script.</param>
/// <param name="target">The path in the mount.</param>
/// <param name="mount">The mount that holds the file.</param>
[SuppressMessage("Design", "CA1001", Justification = "A MemoryStream only holds managed memory.")]
internal sealed class WriteHandle(string path, string target, IWritableFileMount mount) : FileHandle(path)
{
    private readonly MemoryStream _content = new();
    private bool _isChanged;

    public override long Size => _content.Length;

    public override long Position
    {
        get => _content.Position;
        set => _content.Position = Math.Clamp(value, 0, Size);
    }

    public override byte[]? Read(long length) => null;

    public override bool Write(ReadOnlySpan<byte> bytes)
    {
        _content.Write(bytes);
        _isChanged = true;
        return true;
    }

    public override bool Commit()
    {
        var isSaved = !_isChanged || mount.Write(target, _content.GetBuffer().AsSpan(0, (int)Size), append: false);
        _isChanged = false;
        return isSaved;
    }
}
