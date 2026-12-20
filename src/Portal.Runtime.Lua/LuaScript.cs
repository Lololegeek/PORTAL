using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua;

/// <summary>A compiled script and its link to the runtime that owns it.</summary>
internal sealed class LuaScript(LuaRuntime runtime, string name, ILuaFunction function) : ILuaScript
{
    private ILuaFunction? _function = function;

    public string Name { get; } = name;

    public bool IsLoaded => _function is not null;

    public LuaExecutionResult Execute()
    {
        var entryPoint = _function ?? throw new InvalidOperationException($"Script '{Name}' is not loaded.");
        return runtime.Execute(this, () => entryPoint.Invoke());
    }

    public void Unload()
    {
        if (!IsLoaded)
        {
            return;
        }

        runtime.Unload(this);
        Invalidate();
    }

    internal void Invalidate() => _function = null;
}
