using System.Globalization;
using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the conversions between the two forms of Steam identifiers.</summary>
internal sealed class SteamIdFunctions : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("util.SteamIDTo64", arguments =>
        {
            var communityId = SteamId.TryParse(arguments.GetString(0), out var steamId) ? steamId.CommunityId : 0;
            return [ScriptValue.FromText(communityId.ToString(CultureInfo.InvariantCulture))];
        });
        context.Register("util.SteamIDFrom64", arguments =>
        {
            var isValid = ulong.TryParse(
                arguments.GetString(0),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var communityId);
            return [ScriptValue.FromText(SteamId.FromCommunityId(isValid ? communityId : 0).ToString())];
        });
    }
}
