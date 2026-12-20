using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Modules;

/// <summary>Knows which Lua file is being loaded, so that paths can be relative to it.</summary>
internal sealed class FileTracker
{
    private readonly Stack<string> _included = new();

    /// <summary>Returns the innermost included file, or else the script.</summary>
    /// <param name="context">The running context.</param>
    public string? GetCurrent(ILuaExecutionContext context) =>
        _included.TryPeek(out var name) ? name : context.CurrentScript?.Name;

    /// <summary>Runs an included file.</summary>
    /// <param name="name">The name of the file.</param>
    /// <param name="function">The compiled file.</param>
    public ScriptValue[] Run(string name, ILuaFunction function)
    {
        _included.Push(name);
        try
        {
            return function.Invoke();
        }
        finally
        {
            _included.Pop();
        }
    }

    /// <summary>Forgets every file.</summary>
    public void Clear() => _included.Clear();
}
