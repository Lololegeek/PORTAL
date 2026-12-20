using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types.Materials;

/// <summary>Provides <c>Material</c> and the name of the <c>IMaterial</c> it returns. Nothing is read from the game.</summary>
/// <param name="registry">The registry that receives the type.</param>
public sealed class MaterialLibrary(MetaTableRegistry registry) : ILuaLibrary
{
    private const string TypeName = "IMaterial";
    private const int TypeId = 21;

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var metatable = context.CreateTable();
        var materials = new Dictionary<string, ScriptValue>(StringComparer.OrdinalIgnoreCase);
        registry.AddHostType(TypeName, TypeId, metatable);
        metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(metatable);
        AddMethod("GetName", material => material.Name);
        AddMethod("__tostring", material => $"Material [{material.Name}]");
        metatable[ScriptValue.FromText("SetInt")] = ScriptValue.FromFunction(context.CreateFunction("SetInt", arguments =>
        {
            // Shader parameters are accepted but not kept: nothing draws them.
            if (!arguments[0].TryGetHostObject<MaterialReference>(out _))
            {
                throw arguments.BadArgument(0, TypeName);
            }

            return [];
        }));

        context.Register("Material", arguments =>
        {
            var name = LuaText.Decode(arguments.GetString(0));
            if (!materials.TryGetValue(name, out var value))
            {
                value = context.CreateUserData(new MaterialReference(name), metatable);
                materials.Add(name, value);
            }

            // The second value is the time spent loading.
            return [value, ScriptValue.FromNumber(0)];
        });

        void AddMethod(string name, Func<MaterialReference, string> method) =>
            metatable[ScriptValue.FromText(name)] = ScriptValue.FromFunction(context.CreateFunction(name, arguments =>
                arguments[0].TryGetHostObject<MaterialReference>(out var material)
                    ? [ScriptValue.FromText(method(material))]
                    : throw arguments.BadArgument(0, TypeName)));
    }

    private sealed record MaterialReference(string Name);
}
