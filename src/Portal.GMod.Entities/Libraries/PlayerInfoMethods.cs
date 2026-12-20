using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods that read the console variables that a client shares with the server. A host copies them
/// into <see cref="Model.GamePlayer.UserInfo"/>.
/// </summary>
internal sealed class PlayerInfoMethods(EntityTypes types, ScriptRealm realm) : ILuaLibrary
{
    /// <summary>The engine sends at most this many bytes of a value.</summary>
    private const int MaxValueLength = 259;

    public void Install(ILuaExecutionContext context)
    {
        if (realm != ScriptRealm.Server)
        {
            return;
        }

        types.AddPlayerMethod("GetInfo", (player, arguments) =>
            [ScriptValue.FromText(Find(player, arguments) ?? string.Empty)]);
        types.AddPlayerMethod("GetInfoNum", (player, arguments) =>
            [Find(player, arguments) is { } value
                && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                    ? ScriptValue.FromNumber(number)
                    : arguments[2]]);
    }

    private static string? Find(Model.GamePlayer player, HostCallArguments arguments)
    {
        var value = player.UserInfo.GetValueOrDefault(LuaText.Decode(arguments.GetString(1)));
        return value?.Length > MaxValueLength ? value[..MaxValueLength] : value;
    }
}
