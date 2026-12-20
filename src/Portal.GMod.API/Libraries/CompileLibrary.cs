using Portal.GMod.API.Modules;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides the functions that compile text or files. The limits of the runtime still apply to the result.</summary>
internal sealed class CompileLibrary(ILuaModuleResolver? resolver) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("CompileString", arguments =>
        {
            var function = Compile(
                context,
                LuaText.Decode(arguments.GetString(1)),
                LuaText.Decode(arguments.GetString(0)),
                out var error);
            if (function is not null)
            {
                return [ScriptValue.FromFunction(function)];
            }

            // The third argument chooses between reporting the error and returning it.
            if (!arguments[2].IsNil && !arguments[2].IsTruthy)
            {
                return [ScriptValue.FromText(error!.Message)];
            }

            context.ReportError(error!);
            return [ScriptValue.Nil];
        });
        context.Register("CompileFile", arguments =>
        {
            var module = resolver?.Resolve(LuaText.Decode(arguments.GetString(0)), null);
            if (module is null)
            {
                return [ScriptValue.Nil];
            }

            var function = Compile(context, module.Name, module.Source, out var error);
            if (function is null)
            {
                context.ReportError(error!);
                return [ScriptValue.Nil];
            }

            return [ScriptValue.FromFunction(function)];
        });
        context.Register("RunString", arguments => Run(context, arguments));
    }

    private static ScriptValue[] Run(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var name = arguments[1].IsNil ? "RunString" : LuaText.Decode(arguments.GetString(1));
        LuaError? error;
        try
        {
            if (Compile(context, name, LuaText.Decode(arguments.GetString(0)), out error) is { } function)
            {
                function.Invoke();
                return [];
            }
        }
        catch (LuaExecutionException exception)
        {
            error = exception.Error;
        }

        if (!arguments[2].IsNil && !arguments[2].IsTruthy)
        {
            return [ScriptValue.FromText(error!.Message)];
        }

        context.ReportError(error!);
        return [];
    }

    private static ILuaFunction? Compile(ILuaExecutionContext context, string name, string source, out LuaError? error)
    {
        try
        {
            error = null;
            return context.Compile(name, source);
        }
        catch (LuaExecutionException exception)
        {
            error = exception.Error;
            return null;
        }
    }
}
