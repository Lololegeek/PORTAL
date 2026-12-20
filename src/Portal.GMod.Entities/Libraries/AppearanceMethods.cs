using System.Drawing;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about what an entity looks like.</summary>
internal sealed class AppearanceMethods(EntityTypes types) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("GetModel", (entity, _) =>
            [entity.Body.Model is { } model ? ScriptValue.FromText(model) : ScriptValue.Nil]);
        types.AddMethod("SetModel", (entity, arguments) =>
        {
            var model = LuaText.Decode(arguments.GetString(1));
            if (model.Length > 0)
            {
                entity.Body.Model = model.ToLowerInvariant();
            }

            return [];
        });

        types.AddMethod("GetSkin", (entity, _) => [ScriptValue.FromNumber(entity.Body.Skin)]);
        types.AddMethod("SetSkin", (entity, arguments) =>
        {
            entity.Body.Skin = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });

        types.AddMethod("GetMaterial", (entity, _) => [ScriptValue.FromText(entity.Body.Material)]);
        types.AddMethod("SetMaterial", (entity, arguments) =>
        {
            entity.Body.Material = arguments[1].IsNil ? string.Empty : LuaText.Decode(arguments.GetString(1));
            return [];
        });

        types.AddMethod("GetBodygroup", (entity, arguments) =>
            [ScriptValue.FromNumber(entity.Body.GetBodygroup(EngineInteger.From(arguments.GetNumber(1))))]);
        types.AddMethod("SetBodygroup", (entity, arguments) =>
        {
            entity.Body.SetBodygroup(
                EngineInteger.From(arguments.GetNumber(1)),
                EngineInteger.From(arguments.GetNumber(2)));
            return [];
        });

        // One digit per body group, from the first. Other characters leave their group unchanged.
        types.AddMethod("SetBodyGroups", (entity, arguments) =>
        {
            var digits = LuaText.Decode(arguments.GetString(1));
            for (var group = 0; group < digits.Length; group++)
            {
                if (char.IsAsciiDigit(digits[group]))
                {
                    entity.Body.SetBodygroup(group, digits[group] - '0');
                }
            }

            return [];
        });

        types.AddMethod("GetRenderMode", (entity, _) => [ScriptValue.FromNumber(entity.Body.RenderMode)]);
        types.AddMethod("SetRenderMode", (entity, arguments) =>
        {
            entity.Body.RenderMode = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });
        types.AddMethod("GetRenderFX", (entity, _) => [ScriptValue.FromNumber(entity.Body.RenderFx)]);
        types.AddMethod("SetRenderFX", (entity, arguments) =>
        {
            entity.Body.RenderFx = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });

        types.AddMethod("GetColor4Part", (entity, _) => ToNumbers(entity.Body.Color));
        types.AddMethod("SetColor4Part", (entity, arguments) =>
        {
            entity.Body.Color = Color.FromArgb(
                ToComponent(arguments, 4),
                ToComponent(arguments, 1),
                ToComponent(arguments, 2),
                ToComponent(arguments, 3));
            return [];
        });
    }

    private static ScriptValue[] ToNumbers(Color color) =>
    [
        ScriptValue.FromNumber(color.R),
        ScriptValue.FromNumber(color.G),
        ScriptValue.FromNumber(color.B),
        ScriptValue.FromNumber(color.A),
    ];

    private static int ToComponent(HostCallArguments arguments, int index) =>
        Math.Clamp(EngineInteger.From(arguments.GetNumber(index)), byte.MinValue, byte.MaxValue);
}
