using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands.Variables;

/// <summary>Provides the functions that create and find console variables.</summary>
internal sealed class ConsoleVariableFunctions(
    ConsoleVariableTable variables,
    ConsoleVariableType type,
    ScriptRealm realm) : ILuaLibrary
{
    private const long ArchiveFlag = 1 << 7;
    private const long UserInfoFlag = 1 << 9;

    public void Install(ILuaExecutionContext context)
    {
        type.Install(context, variables);
        context.Register("CreateConVar", arguments =>
            [Create(arguments, GetFlags(arguments[2]), help: 3, min: 4, max: 5)]);
        if (realm == ScriptRealm.Client)
        {
            context.Register("CreateClientConVar", arguments =>
            {
                // Variables are saved unless the script refuses, and only sent to the server on demand.
                var flags = (arguments[2].IsNil || arguments[2].IsTruthy ? ArchiveFlag : 0)
                    | (arguments[3].IsTruthy ? UserInfoFlag : 0);
                return [Create(arguments, flags, help: 4, min: 5, max: 6)];
            });
        }

        foreach (var name in (string[])["GetConVar", "GetConVar_Internal"])
        {
            context.Register(name, arguments => [Find(arguments) is { } variable ? type.ToValue(variable) : ScriptValue.Nil]);
        }

        context.Register("ConVarExists", arguments => [ScriptValue.FromBoolean(Find(arguments) is not null)]);
        context.Register("GetConVarString", arguments => [ScriptValue.FromText(Find(arguments)?.Value ?? string.Empty)]);
        context.Register("GetConVarNumber", arguments => [ScriptValue.FromNumber(Find(arguments)?.Number ?? 0)]);
        context.Register("GetHostName", _ =>
            [ScriptValue.FromText(variables.TryGet("hostname", out var name) ? name.Value : string.Empty)]);
    }

    private ConsoleVariable? Find(HostCallArguments arguments) =>
        variables.TryGet(LuaText.Decode(arguments.GetString(0)), out var variable) ? variable : null;

    private ScriptValue Create(HostCallArguments arguments, long flags, int help, int min, int max) =>
        type.ToValue(variables.GetOrAdd(new ConsoleVariable(
            LuaText.Decode(arguments.GetString(0)),
            GetDefault(arguments))
        {
            Flags = flags,
            Help = arguments[help].IsNil ? string.Empty : LuaText.Decode(arguments.GetString(help)),
            Min = arguments.GetOptionalNumber(min),
            Max = arguments.GetOptionalNumber(max),
        }));

    private static string GetDefault(HostCallArguments arguments) => arguments[1].Kind == ScriptValueKind.Boolean
        ? arguments[1].IsTruthy ? "1" : "0"
        : LuaText.Decode(arguments.GetString(1));

    /// <summary>Flags are a number or a list of numbers.</summary>
    private static long GetFlags(ScriptValue value)
    {
        if (value.TryGetNumber(out var number))
        {
            return (long)number;
        }

        return value.TryGetTable(out var table)
            ? table.Entries.Aggregate(0L, (flags, entry) =>
                entry.Value.TryGetNumber(out var flag) ? flags | (long)flag : flags)
            : 0;
    }
}
