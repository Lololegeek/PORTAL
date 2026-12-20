using Portal.GMod.Entities;
using Portal.GMod.Entities.Libraries;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.UserMessages;

/// <summary>
/// Provides <c>RecipientFilter</c> and the <c>CRecipientFilter</c> type. The methods that need the visibility of the
/// map are left to the catalog, which makes them raise a compatibility error.
/// </summary>
internal sealed class RecipientFilterType(MetaTableRegistry registry, PlayerManager players) : ILuaLibrary
{
    private const string TypeName = "CRecipientFilter";
    private const int TypeId = 18;

    public void Install(ILuaExecutionContext context)
    {
        var metatable = context.CreateTable();
        registry.AddHostType(TypeName, TypeId, metatable);
        metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(metatable);
        metatable[ScriptValue.FromText("MetaName")] = ScriptValue.FromText(TypeName);

        context.Register("RecipientFilter", arguments =>
            [context.CreateUserData(new RecipientFilter(arguments[0].IsTruthy), metatable)]);

        Add("AddAllPlayers", (filter, _) => players.All.ToList().ForEach(filter.Add));
        Add("RemoveAllPlayers", (filter, _) => filter.RemoveWhere(_ => true));
        Add("AddPlayer", (filter, arguments) => filter.Add(GetPlayer(arguments)));
        Add("RemovePlayer", (filter, arguments) => filter.Remove(GetPlayer(arguments)));
        Add("AddPlayers", (filter, arguments) => GetPlayers(arguments).ForEach(filter.Add));
        Add("RemovePlayers", (filter, arguments) => GetPlayers(arguments).ForEach(filter.Remove));
        Add("AddRecipientsByTeam", (filter, arguments) =>
        {
            var team = EngineInteger.From(arguments.GetNumber(1));
            players.All.Where(player => player.Team == team).ToList().ForEach(filter.Add);
        });
        Add("RemoveRecipientsByTeam", (filter, arguments) =>
        {
            var team = EngineInteger.From(arguments.GetNumber(1));
            filter.RemoveWhere(player => player.Team == team);
        });
        Add("RemoveMismatchedPlayers", (filter, arguments) =>
        {
            var kept = GetPlayers(arguments);
            filter.RemoveWhere(player => !kept.Contains(player));
        });
        AddGetter("GetCount", filter => ScriptValue.FromNumber(filter.Players.Count));
        AddGetter("GetPlayers", filter =>
        {
            var list = context.CreateTable();
            for (var i = 0; i < filter.Players.Count; i++)
            {
                list[ScriptValue.FromNumber(i + 1)] = filter.Players[i].Value;
            }

            return ScriptValue.FromTable(list);
        });
        AddGetter("__tostring", filter => ScriptValue.FromText($"RecipientFilter [{filter.Players.Count} players]"));

        void Add(string name, Action<RecipientFilter, HostCallArguments> method) =>
            metatable[ScriptValue.FromText(name)] = ScriptValue.FromFunction(context.CreateFunction(name, arguments =>
            {
                method(Get(arguments), arguments);
                return [];
            }));

        void AddGetter(string name, Func<RecipientFilter, ScriptValue> method) =>
            metatable[ScriptValue.FromText(name)] = ScriptValue.FromFunction(context.CreateFunction(name, arguments =>
                [method(Get(arguments))]));
    }

    /// <summary>Gets the filter of a Lua value, or <see langword="null"/>.</summary>
    public static RecipientFilter? Find(ScriptValue value) =>
        value.TryGetHostObject<RecipientFilter>(out var filter) ? filter : null;

    private static RecipientFilter Get(HostCallArguments arguments) =>
        Find(arguments[0]) ?? throw arguments.BadArgument(0, TypeName);

    private static GamePlayer GetPlayer(HostCallArguments arguments) =>
        EntityLibrary.FindPlayer(arguments[1]) ?? throw arguments.BadArgument(1, "Player");

    /// <summary>The players of a table or of another filter.</summary>
    private static List<GamePlayer> GetPlayers(HostCallArguments arguments)
    {
        if (Find(arguments[1]) is { } other)
        {
            return [.. other.Players];
        }

        return arguments[1].TryGetTable(out var table)
            ? [.. table.Entries.Select(entry => EntityLibrary.FindPlayer(entry.Value)).OfType<GamePlayer>()]
            : throw arguments.BadArgument(1, "table or CRecipientFilter");
    }
}
