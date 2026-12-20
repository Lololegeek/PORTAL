using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Provides the functions of <c>util</c> about the names of messages.</summary>
internal sealed class NetworkStringFunctions(NetworkStringTable strings, ScriptRealm realm) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("util.NetworkStringToID", arguments =>
        {
            strings.TryGetId(arguments.GetString(0), out var id);
            return [ScriptValue.FromNumber(id)];
        });
        context.Register("util.NetworkIDToString", arguments =>
        {
            var id = arguments.GetNumber(0);
            return id is >= 1 and <= NetworkStringTable.Capacity && strings.TryGetName((int)id, out var name)
                ? [ScriptValue.FromByteString(name)]
                : [ScriptValue.Nil];
        });

        if (realm == ScriptRealm.Server)
        {
            context.Register("util.AddNetworkString", arguments =>
            {
                var name = arguments.GetString(0);
                if (!strings.TryAdd(name, out var id))
                {
                    context.WriteLine($"Warning:  Table networkstring is full, can't add {LuaText.Decode(name)}");
                }

                return [ScriptValue.FromNumber(id)];
            });
        }
    }
}
