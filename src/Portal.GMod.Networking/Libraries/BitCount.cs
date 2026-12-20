using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Reads the size of an integer.</summary>
internal static class BitCount
{
    /// <summary>Gets an argument between 1 and 32.</summary>
    public static int Get(HostCallArguments arguments, int index)
    {
        var count = arguments.GetNumber(index);
        return count is >= 1 and < 33 ? (int)count : throw arguments.BadArgument(index, "number from 1 to 32");
    }
}
