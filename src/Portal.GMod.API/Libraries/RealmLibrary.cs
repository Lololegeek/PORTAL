using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides the globals that tell a script where it runs.</summary>
internal sealed class RealmLibrary(ScriptRealm realm) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        var isServer = realm == ScriptRealm.Server;
        context.SetGlobal("SERVER", ScriptValue.FromBoolean(isServer));
        context.SetGlobal("CLIENT", ScriptValue.FromBoolean(!isServer));
        context.SetGlobal(isServer ? "GAME_DLL" : "CLIENT_DLL", ScriptValue.FromBoolean(true));
    }
}
