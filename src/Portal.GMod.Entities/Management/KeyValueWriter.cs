using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.GMod.Hooks;
using Portal.GMod.Types.Triplets;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Management;

/// <summary>Gives an entity a key value, as a map or <c>Entity:SetKeyValue</c> does.</summary>
internal sealed class KeyValueWriter(EngineEvents events, ScriptedEntities scripts)
{
    /// <summary>Applies a key value. The gamemode can change the value, and a scripted entity can keep it.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="key">The key, as a byte string.</param>
    /// <param name="value">The value, as a byte string.</param>
    public void Write(GameEntity entity, string key, string value)
    {
        var replacement = events.Fire(
            "EntityKeyValue",
            entity.Value,
            ScriptValue.FromByteString(key),
            ScriptValue.FromByteString(value));
        if (replacement.TryGetByteString(out var text))
        {
            value = text;
        }

        ScriptValue[] pair = [ScriptValue.FromByteString(key), ScriptValue.FromByteString(value)];
        if (scripts.Call(entity, "KeyValue", pair).IsTruthy)
        {
            // The entity handled the value itself.
            return;
        }

        scripts.Call(entity, "SetNetworkKeyValue", pair);
        if (!ApplyProperty(entity, key.ToLowerInvariant(), value))
        {
            entity.KeyValues[key] = pair[1];
        }
    }

    /// <summary>Some keys set a property of the entity instead of being kept.</summary>
    private static bool ApplyProperty(GameEntity entity, string key, string value)
    {
        switch (key)
        {
            case "origin":
                entity.MoveTo(entity.WorldTransform with { Position = TripletParser.Parse(value) });
                return true;
            case "angles":
                entity.MoveTo(entity.WorldTransform with { Angles = TripletParser.Parse(value) });
                return true;
            case "model":
                entity.Body.Model = LuaText.Decode(value);
                return true;
            case "targetname":
                entity.TargetName = value;
                return true;
            default:
                return false;
        }
    }
}
