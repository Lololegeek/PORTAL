namespace Portal.GMod.Files.Handles;

/// <summary>A file open for reading.</summary>
internal sealed class ReadHandle(string path, byte[] content) : FileHandle(path)
{
    private long _position;

    public override long Size => content.Length;

    public override long Position
    {
        get => _position;
        set => _position = Math.Clamp(value, 0, Size);
    }

    public override byte[] Read(long length)
    {
        var start = (int)_position;
        Position = _position + Math.Min(length, Size - _position);
        return content[start..(int)_position];
    }

    public override bool Write(ReadOnlySpan<byte> bytes) => false;

    public override bool Commit() => true;
}
