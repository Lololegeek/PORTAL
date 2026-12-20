using Lua.IO;

namespace Portal.Runtime.Lua.Sandbox;

/// <summary>Refuses access to the host's standard streams.</summary>
internal sealed class DeniedStandardIO : ILuaStandardIO
{
    public ILuaStream Input => throw Denied();

    public ILuaStream Output => throw Denied();

    public ILuaStream Error => throw Denied();

    private static IOException Denied() => new("standard stream access is denied by the PORTAL sandbox");
}
