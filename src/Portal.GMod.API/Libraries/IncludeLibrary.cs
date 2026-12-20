using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides <c>include</c>.</summary>
internal sealed class IncludeLibrary(ILuaModuleResolver? resolver) : ILuaLibrary
{
    private readonly Stack<string> _activeModules = new();

    public void Install(ILuaExecutionContext context)
    {
        _activeModules.Clear();
        context.Register("include", arguments => Include(context, arguments));
    }

    private ScriptValue[] Include(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var path = LuaText.Decode(arguments.GetString(0));
        var requester = _activeModules.TryPeek(out var active) ? active : context.CurrentScript?.Name;
        var module = resolver?.Resolve(path, requester)
            ?? throw new LuaExecutionException(LuaErrorKind.Runtime, $"couldn't include file '{path}': file not found");

        var function = context.Compile(module.Name, module.Source);
        _activeModules.Push(module.Name);
        try
        {
            return function.Invoke();
        }
        finally
        {
            _activeModules.Pop();
        }
    }
}
