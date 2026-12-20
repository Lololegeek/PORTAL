using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Management;

/// <summary>Calls Lua code on behalf of the engine, which reports errors and goes on.</summary>
internal sealed class EngineEvents
{
    private ILuaExecutionContext? _context;

    public void Install(ILuaExecutionContext context) => _context = context;

    /// <summary>Runs a hook. Like the engine, it calls <c>hook.Call</c>, which administration mods replace.</summary>
    public void Fire(string eventName, params ScriptValue[] arguments)
    {
        if (_context!.GetGlobal("hook").TryGetTable(out var library)
            && library[ScriptValue.FromText("Call")].TryGetFunction(out var call))
        {
            Invoke(call, null, [ScriptValue.FromText(eventName), _context.GetGlobal("GAMEMODE"), .. arguments]);
        }
    }

    /// <summary>Calls a function and reports its error, if any.</summary>
    public void Invoke(ILuaFunction function, ILuaScript? owner, params ScriptValue[] arguments)
    {
        try
        {
            _context!.RunAs(owner, () => function.Invoke(arguments));
        }
        catch (LuaExecutionException exception)
        {
            _context!.ReportError(exception.Error);
        }
    }
}
