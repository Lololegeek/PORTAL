using Lua;
using Lua.Standard;

namespace Portal.Runtime.Lua.Standard;

/// <summary>
/// Restricts <c>debug.getinfo</c> to positions and names. Its <c>func</c> and <c>activelines</c> fields are removed,
/// so a script cannot reach the functions of its callers.
/// </summary>
internal static class DebugInfo
{
    private static readonly string[] _hiddenFields = ["func", "activelines"];

    public static void Install(LuaTable environment)
    {
        var debug = environment["debug"].Read<LuaTable>();
        debug["getinfo"] = new LuaFunction("getinfo", async (context, token) =>
        {
            var count = await DebugLibrary.Instance.GetInfo(context, token).ConfigureAwait(false);
            if (count > 0 && context.State.Stack.GetBuffer()[context.ReturnFrameBase].TryRead<LuaTable>(out var info))
            {
                foreach (var field in _hiddenFields)
                {
                    info[field] = LuaValue.Nil;
                }
            }

            return count;
        });
    }
}
