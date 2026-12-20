using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>Calls Lua code on behalf of the engine, which reports errors and goes on.</summary>
public sealed class EngineEvents
{
    private ILuaExecutionContext? _context;

    private ILuaExecutionContext Context =>
        _context ?? throw new InvalidOperationException("The library that owns these events is not installed.");

    /// <summary>Selects the environment. Call it when the library that owns this object is installed.</summary>
    /// <param name="context">The environment.</param>
    public void Install(ILuaExecutionContext context) => _context = context;

    /// <summary>Runs a hook. Like the engine, it calls <c>hook.Call</c>, which administration mods replace.</summary>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="arguments">The arguments of the hook.</param>
    /// <returns>The first value that a hook or the gamemode returned, or <c>nil</c>.</returns>
    public ScriptValue Fire(string eventName, params ScriptValue[] arguments) =>
        CallLibrary("hook", "Call", [ScriptValue.FromText(eventName), Context.GetGlobal("GAMEMODE"), .. arguments]);

    /// <summary>Calls a function of a global library, if it exists.</summary>
    /// <param name="library">The name of the library.</param>
    /// <param name="name">The name of the function.</param>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The first value it returned, or <c>nil</c> if it failed or does not exist.</returns>
    public ScriptValue CallLibrary(string library, string name, params ScriptValue[] arguments) =>
        Context.GetGlobal(library).TryGetTable(out var table)
        && table[ScriptValue.FromText(name)].TryGetFunction(out var function)
            ? Invoke(function, null, arguments)
            : ScriptValue.Nil;

    /// <summary>Finds a method of a Lua object, including through its metatable.</summary>
    /// <param name="target">The object.</param>
    /// <param name="name">The name of the method.</param>
    /// <returns>The function, or <see langword="null"/>.</returns>
    public ILuaFunction? FindMethod(ScriptValue target, string name) =>
        Context.Index(target, name).TryGetFunction(out var function) ? function : null;

    /// <summary>Calls a function and reports its error, if any.</summary>
    /// <param name="function">The function.</param>
    /// <param name="owner">The script responsible for the function, if known.</param>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The first value it returned, or <c>nil</c> if it failed.</returns>
    public ScriptValue Invoke(ILuaFunction function, ILuaScript? owner, params ScriptValue[] arguments)
    {
        ArgumentNullException.ThrowIfNull(function);
        var result = ScriptValue.Nil;
        TryRun(() => result = Context.RunAs(owner, () => function.Invoke(arguments)).FirstOrDefault());
        return result;
    }

    /// <summary>Runs host code that may raise a Lua error, and reports it.</summary>
    /// <param name="action">The code.</param>
    /// <returns>Whether there was no error.</returns>
    public bool TryRun(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        try
        {
            action();
            return true;
        }
        catch (LuaExecutionException exception)
        {
            Context.ReportError(exception.Error);
            return false;
        }
    }
}
