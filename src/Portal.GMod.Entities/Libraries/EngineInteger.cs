namespace Portal.GMod.Entities.Libraries;

/// <summary>Converts Lua numbers to the 32-bit integers of the engine.</summary>
public static class EngineInteger
{
    /// <summary>Drops the fraction and limits the number to the range of an integer. NaN becomes 0.</summary>
    /// <param name="number">The Lua number.</param>
    /// <returns>The integer.</returns>
    public static int From(double number) =>
        double.IsNaN(number) ? 0 : (int)Math.Clamp(number, int.MinValue, int.MaxValue);
}
