using Portal.GMod.API.Modules;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides <c>include</c>.</summary>
internal sealed class IncludeLibrary(ILuaModuleResolver? resolver, FileTracker files) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        files.Clear();
        context.Register("include", arguments => Include(context, arguments));
    }

    private ScriptValue[] Include(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var path = LuaText.Decode(arguments.GetString(0));
        var module = resolver?.Resolve(path, files.GetCurrent(context))
            ?? throw new LuaExecutionException(LuaErrorKind.Runtime, $"couldn't include file '{path}': file not found");

        return files.Run(module.Name, context.Compile(module.Name, module.Source));
    }
}
