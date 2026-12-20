using System.Globalization;
using System.Numerics;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types.Triplets;

/// <summary>Exposes a <see cref="Triplet"/> type to Lua, with the members vectors and angles have in common.</summary>
/// <typeparam name="T">The host type.</typeparam>
internal sealed class TripletType<T>
    where T : Triplet, new()
{
    private readonly string _name;
    private readonly int _typeId;
    private readonly string _numberFormat;
    private readonly bool _scalesByComponent;
    private readonly Dictionary<ScriptValue, int> _componentIndexes = [];
    private ILuaExecutionContext? _context;
    private ILuaTable? _metatable;

    /// <param name="name">The Lua type name.</param>
    /// <param name="typeId">The number returned by <c>TypeID</c>.</param>
    /// <param name="numberFormat">The .NET format <c>tostring</c> uses for each component.</param>
    /// <param name="scalesByComponent">Whether two objects can be multiplied and divided component by component.</param>
    /// <param name="componentNames">The space-separated names of each component.</param>
    public TripletType(
        string name,
        int typeId,
        string numberFormat,
        bool scalesByComponent,
        params string[] componentNames)
    {
        _name = name;
        _typeId = typeId;
        _numberFormat = numberFormat;
        _scalesByComponent = scalesByComponent;
        for (var i = 0; i < componentNames.Length; i++)
        {
            _componentIndexes[ScriptValue.FromNumber(i + 1)] = i;
            foreach (var alias in componentNames[i].Split(' '))
            {
                _componentIndexes[ScriptValue.FromText(alias)] = i;
            }
        }
    }

    public void Install(ILuaExecutionContext context, MetaTableRegistry registry)
    {
        _context = context;
        _metatable = context.CreateTable();
        registry.AddHostType(_name, _typeId, _metatable);

        InstallMetamethods();
        InstallMethods();
        context.Register(_name, Construct);
    }

    public ScriptValue Create(Vector3 components) =>
        _context!.CreateUserData(new T { Components = components }, _metatable!);

    public T Get(HostCallArguments arguments, int index) =>
        arguments[index].TryGetHostObject<T>(out var value) ? value : throw arguments.BadArgument(index, _name);

    /// <summary>Adds a method. Its first argument is the object it is called on.</summary>
    public void AddMethod(string name, Func<T, HostCallArguments, ScriptValue[]> method) =>
        _metatable![ScriptValue.FromText(name)] = ScriptValue.FromFunction(
            _context!.CreateFunction(name, arguments => method(Get(arguments, 0), arguments)));

    /// <summary>Adds a method that changes the object and returns nothing.</summary>
    public void AddMutator(string name, Func<T, HostCallArguments, Vector3> compute) => AddMethod(name, (self, arguments) =>
    {
        self.Components = compute(self, arguments);
        return [];
    });

    private void InstallMetamethods()
    {
        AddMethod("__index", GetMember);
        AddMethod("__newindex", SetMember);
        AddMethod("__tostring", (self, _) => [ScriptValue.FromText(Format(self.Components))]);
        AddMethod("__unm", (self, _) => [Create(-self.Components)]);
        AddMethod("__add", (self, arguments) => [Create(self.Components + Get(arguments, 1).Components)]);
        AddMethod("__sub", (self, arguments) => [Create(self.Components - Get(arguments, 1).Components)]);
        AddMethod("__div", (self, arguments) => [Create(self.Components / GetFactor(arguments, 1))]);
        AddFunction("__mul", arguments => [Multiply(arguments)]);
        AddFunction("__eq", arguments => [ScriptValue.FromBoolean(AreEqual(arguments[0], arguments[1]))]);
        AddFunction("__concat", arguments => [Concatenate(arguments)]);
    }

    /// <summary>Multiplies two operands. The number can be on either side.</summary>
    private ScriptValue Multiply(HostCallArguments arguments) =>
        arguments[0].TryGetNumber(out var factor)
            ? Create(Get(arguments, 1).Components * (float)factor)
            : Create(Get(arguments, 0).Components * GetFactor(arguments, 1));

    private void InstallMethods()
    {
        AddMutator("Add", (self, arguments) => self.Components + Get(arguments, 1).Components);
        AddMutator("Sub", (self, arguments) => self.Components - Get(arguments, 1).Components);
        AddMutator("Mul", (self, arguments) => self.Components * GetFactor(arguments, 1));
        AddMutator("Div", (self, arguments) => self.Components / GetFactor(arguments, 1));
        AddMutator("Set", (_, arguments) => Get(arguments, 1).Components);
        AddMutator("SetUnpacked", (_, arguments) => GetComponents(arguments, 1));
        AddMutator("Zero", (_, _) => Vector3.Zero);
        AddMethod("IsZero", (self, _) => [ScriptValue.FromBoolean(self.Components == Vector3.Zero)]);
        AddMethod("IsEqualTol", IsEqualWithTolerance);
        AddMethod("Unpack", (self, _) => ToNumbers(self.Components));
        AddMethod("ToTable", ToTable);
    }

    private void AddFunction(string name, HostFunction function) =>
        _metatable![ScriptValue.FromText(name)] = ScriptValue.FromFunction(_context!.CreateFunction(name, function));

    private ScriptValue[] Construct(HostCallArguments arguments)
    {
        if (arguments[0].TryGetHostObject<T>(out var original))
        {
            return [Create(original.Components)];
        }

        return [Create(arguments[0].TryGetByteString(out var text) && arguments.Count == 1
            ? TripletParser.Parse(text)
            : GetComponents(arguments, 0))];
    }

    private ScriptValue[] GetMember(T self, HostCallArguments arguments)
    {
        var key = arguments[1];
        return [_componentIndexes.TryGetValue(key, out var index)
            ? ScriptValue.FromNumber(self.Components[index])
            : key.IsNil ? ScriptValue.Nil : _metatable![key]];
    }

    private ScriptValue[] SetMember(T self, HostCallArguments arguments)
    {
        if (!_componentIndexes.TryGetValue(arguments[1], out var index))
        {
            throw new LuaExecutionException(LuaErrorKind.Runtime, $"{_name} has no component '{arguments[1]}' to set");
        }

        var components = self.Components;
        components[index] = (float)arguments.GetNumber(2);
        self.Components = components;
        return [];
    }

    private ScriptValue[] IsEqualWithTolerance(T self, HostCallArguments arguments)
    {
        var difference = Vector3.Abs(self.Components - Get(arguments, 1).Components);
        var tolerance = arguments.GetNumber(2);
        return [ScriptValue.FromBoolean(
            difference.X <= tolerance && difference.Y <= tolerance && difference.Z <= tolerance)];
    }

    private ScriptValue[] ToTable(T self, HostCallArguments arguments)
    {
        var table = _context!.CreateTable();
        for (var i = 0; i < 3; i++)
        {
            table[ScriptValue.FromNumber(i + 1)] = ScriptValue.FromNumber(self.Components[i]);
        }

        return [ScriptValue.FromTable(table)];
    }

    private Vector3 GetFactor(HostCallArguments arguments, int index)
    {
        if (_scalesByComponent && arguments[index].TryGetHostObject<T>(out var value))
        {
            return value.Components;
        }

        return new Vector3((float)arguments.GetNumber(index));
    }

    private ScriptValue Concatenate(HostCallArguments arguments) =>
        ScriptValue.FromByteString(ToText(arguments, 0) + ToText(arguments, 1));

    private string ToText(HostCallArguments arguments, int index) =>
        arguments[index].TryGetHostObject<T>(out var value) ? Format(value.Components) : arguments.GetString(index);

    private string Format(Vector3 components) => string.Join(
        ' ',
        Enumerable.Range(0, 3).Select(i => ((double)components[i]).ToString(_numberFormat, CultureInfo.InvariantCulture)));

    private static bool AreEqual(ScriptValue left, ScriptValue right) =>
        left.TryGetHostObject<T>(out var first)
        && right.TryGetHostObject<T>(out var second)
        && first.Components == second.Components;

    private static Vector3 GetComponents(HostCallArguments arguments, int start) => new(
        (float)(arguments.GetOptionalNumber(start) ?? 0),
        (float)(arguments.GetOptionalNumber(start + 1) ?? 0),
        (float)(arguments.GetOptionalNumber(start + 2) ?? 0));

    private static ScriptValue[] ToNumbers(Vector3 components) =>
    [
        ScriptValue.FromNumber(components.X),
        ScriptValue.FromNumber(components.Y),
        ScriptValue.FromNumber(components.Z),
    ];
}
