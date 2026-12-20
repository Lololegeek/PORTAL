using System.Globalization;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands.Variables;

/// <summary>Exposes console variables to Lua as the <c>ConVar</c> type.</summary>
internal sealed class ConsoleVariableType(MetaTableRegistry registry)
{
    private const string TypeName = "ConVar";
    private const int TypeId = 27;

    private readonly Dictionary<ConsoleVariable, ScriptValue> _values = [];
    private ILuaExecutionContext? _context;
    private ILuaTable? _metatable;

    public void Install(ILuaExecutionContext context, ConsoleVariableTable variables)
    {
        _context = context;
        _values.Clear();
        _metatable = context.CreateTable();
        registry.AddHostType(TypeName, TypeId, _metatable);
        _metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(_metatable);

        AddGetter("__tostring", variable => ScriptValue.FromText($"ConVar [{variable.Name}]"));
        AddGetter("GetName", variable => ScriptValue.FromText(variable.Name));
        AddGetter("GetString", variable => ScriptValue.FromText(variable.Value));
        AddGetter("GetFloat", variable => ScriptValue.FromNumber(variable.Number));
        AddGetter("GetInt", variable => ScriptValue.FromNumber(Math.Truncate(variable.Number)));
        AddGetter("GetBool", variable => ScriptValue.FromBoolean(Math.Truncate(variable.Number) != 0));
        AddGetter("GetDefault", variable => ScriptValue.FromText(variable.Default));
        AddGetter("GetHelpText", variable => ScriptValue.FromText(variable.Help));
        AddGetter("GetFlags", variable => ScriptValue.FromNumber(variable.Flags));
        AddGetter("GetMin", variable => ToOptionalNumber(variable.Min));
        AddGetter("GetMax", variable => ToOptionalNumber(variable.Max));
        AddMethod("IsFlagSet", (variable, arguments) =>
        {
            var flag = (long)arguments.GetNumber(1);
            return [ScriptValue.FromBoolean((variable.Flags & flag) == flag)];
        });

        AddSetter("SetString", arguments => LuaText.Decode(arguments.GetString(1)));
        AddSetter("SetFloat", arguments => arguments.GetNumber(1).ToString(CultureInfo.InvariantCulture));
        AddSetter("SetInt", arguments => Math.Truncate(arguments.GetNumber(1)).ToString(CultureInfo.InvariantCulture));
        AddSetter("SetBool", arguments => arguments[1].IsTruthy ? "1" : "0");
        AddMethod("Revert", (variable, _) =>
        {
            variables.Set(variable, variable.Default);
            return [];
        });

        void AddSetter(string name, Func<HostCallArguments, string> getValue) =>
            AddMethod(name, (variable, arguments) =>
            {
                variables.Set(variable, getValue(arguments));
                return [];
            });
    }

    /// <summary>Gets the Lua value of a variable, which is always the same.</summary>
    public ScriptValue ToValue(ConsoleVariable variable)
    {
        if (!_values.TryGetValue(variable, out var value))
        {
            value = _context!.CreateUserData(variable, _metatable!);
            _values.Add(variable, value);
        }

        return value;
    }

    private static ScriptValue ToOptionalNumber(double? number) =>
        number is { } value ? ScriptValue.FromNumber(value) : ScriptValue.Nil;

    private void AddGetter(string name, Func<ConsoleVariable, ScriptValue> getter) =>
        AddMethod(name, (variable, _) => [getter(variable)]);

    private void AddMethod(string name, Func<ConsoleVariable, HostCallArguments, ScriptValue[]> method) =>
        _metatable![ScriptValue.FromText(name)] = ScriptValue.FromFunction(_context!.CreateFunction(name, arguments =>
            arguments[0].TryGetHostObject<ConsoleVariable>(out var variable)
                ? method(variable, arguments)
                : throw arguments.BadArgument(0, TypeName)));
}
