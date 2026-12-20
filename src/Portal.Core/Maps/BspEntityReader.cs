using System.Buffers.Binary;
using System.Text;
using Portal.GMod.Entities.Model;

namespace Portal.Core.Maps;

/// <summary>Reads the entities of a Source map file (<c>.bsp</c>), which are text in its first lump.</summary>
public static class BspEntityReader
{
    private const int HeaderSize = 8 + (64 * 16);
    private const int MaxEntityBytes = 64 * 1024 * 1024;
    private static readonly byte[] _identifier = "VBSP"u8.ToArray();

    /// <summary>Reads the entities of a map.</summary>
    /// <param name="path">The map file.</param>
    /// <exception cref="InvalidDataException">The file is not a map that PORTAL can read.</exception>
    /// <exception cref="IOException">The file cannot be read.</exception>
    public static IReadOnlyList<MapEntity> Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var file = File.OpenRead(path);
        var header = new byte[HeaderSize];
        file.ReadExactly(header);
        if (!header.AsSpan(0, 4).SequenceEqual(_identifier))
        {
            throw new InvalidDataException($"'{Path.GetFileName(path)}' is not a Source map.");
        }

        // The first lump: offset, length, version, and the uncompressed size when it is compressed.
        var offset = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(8));
        var length = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(12));
        var uncompressedLength = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(20));
        if (uncompressedLength != 0)
        {
            throw new InvalidDataException("PORTAL cannot read maps whose entities are compressed.");
        }

        if (offset < HeaderSize || length is < 0 or > MaxEntityBytes || (long)offset + length > file.Length)
        {
            throw new InvalidDataException($"The entities of '{Path.GetFileName(path)}' are outside the file.");
        }

        var text = new byte[length];
        file.Position = offset;
        file.ReadExactly(text);
        return EntityTextParser.Parse(Encoding.Latin1.GetString(text).TrimEnd('\0'));
    }
}
