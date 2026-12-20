using System.Buffers.Binary;
using System.Text;

namespace Portal.GMod.Files.Handles;

/// <summary>An open file. The contents stay in memory and <see cref="Commit"/> sends changes to the mount.</summary>
internal abstract class FileHandle(string path)
{
    /// <summary>The longest line <see cref="ReadLine"/> returns.</summary>
    private const int MaxLineLength = 8192;

    /// <summary>The path given by the script.</summary>
    public string Path { get; } = path;

    public bool IsClosed { get; private set; }

    /// <summary>The size of the file in bytes.</summary>
    public abstract long Size { get; }

    /// <summary>The position of the next byte, between 0 and <see cref="Size"/>.</summary>
    public abstract long Position { get; set; }

    /// <summary>Reads bytes and moves forward.</summary>
    /// <param name="length">The number of bytes.</param>
    /// <returns>The bytes, fewer at the end of the file, or <see langword="null"/> for a file open for writing.</returns>
    public abstract byte[]? Read(long length);

    /// <summary>Writes bytes and moves forward.</summary>
    /// <returns>Whether the file is open for writing.</returns>
    public abstract bool Write(ReadOnlySpan<byte> bytes);

    /// <summary>Sends the changes to the mount.</summary>
    /// <returns>Whether nothing was lost.</returns>
    public abstract bool Commit();

    /// <summary>Saves the changes and makes the handle unusable.</summary>
    /// <returns>Whether nothing was lost.</returns>
    public bool Close()
    {
        IsClosed = true;
        return Commit();
    }

    /// <summary>Reads one number.</summary>
    /// <returns>The bytes, or <see langword="null"/> when the file ends before.</returns>
    public byte[]? ReadExactly(int length) => Read(length) is { } bytes && bytes.Length == length ? bytes : null;

    /// <summary>Reads up to a line feed, which is part of the result. A null character also ends the line.</summary>
    /// <returns>The bytes, or <see langword="null"/> at the end of the file.</returns>
    public byte[]? ReadLine()
    {
        var start = Position;
        if (Read(MaxLineLength) is not { Length: > 0 } bytes)
        {
            return null;
        }

        var end = bytes.AsSpan().IndexOfAny((byte)'\n', (byte)0);
        if (end < 0)
        {
            return bytes;
        }

        bytes[end] = (byte)'\n';
        Position = start + end + 1;
        return bytes[..(end + 1)];
    }
}
