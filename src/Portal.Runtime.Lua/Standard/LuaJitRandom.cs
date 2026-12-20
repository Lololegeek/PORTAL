using Lua;

namespace Portal.Runtime.Lua.Standard;

/// <summary>
/// Replaces <c>math.random</c> and <c>math.randomseed</c> with the formulas of LuaJIT, which Garry's Mod uses. Unlike
/// Lua 5.2, LuaJIT checks no interval: <c>math.random(0)</c> returns 1, and bounds keep their fraction. The sequence
/// differs from LuaJIT's.
/// </summary>
internal static class LuaJitRandom
{
    public static void Install(LuaTable environment)
    {
        var random = new Random();
        var math = environment["math"].Read<LuaTable>();
        math["random"] = new LuaFunction("random", (context, _) =>
        {
            var value = random.NextDouble();
            if (context.ArgumentCount >= 2)
            {
                var low = context.GetArgument<double>(0);
                var high = context.GetArgument<double>(1);
                value = Math.Floor(value * (high - low + 1)) + low;
            }
            else if (context.ArgumentCount == 1)
            {
                value = Math.Floor(value * context.GetArgument<double>(0)) + 1;
            }

            return new(context.Return(value));
        });
        math["randomseed"] = new LuaFunction("randomseed", (context, _) =>
        {
            var seed = context.GetArgument<double>(0);
            random = new Random(double.IsFinite(seed) ? unchecked((int)(long)seed) : 0);
            return new(context.Return());
        });
    }
}
