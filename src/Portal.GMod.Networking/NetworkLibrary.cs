using Portal.GMod.Entities.Management;
using Portal.GMod.Hooks;
using Portal.GMod.Networking.Libraries;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.GMod.Networking.UserMessages;
using Portal.GMod.Types;
using Portal.GMod.Types.MetaTables;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking;

/// <summary>Provides the <c>net</c> library and the network strings. Install it after the entities.</summary>
public sealed class NetworkLibrary : ILuaLibrary
{
    private static readonly string[] _scripts = ["net.lua"];

    private readonly EngineEvents _events = new();
    private readonly MessageState _state = new();
    private readonly NetworkStringTable _strings;
    private readonly bool _isServer;
    private readonly IReadOnlyList<ILuaLibrary> _parts;

    /// <summary>Creates the library.</summary>
    /// <param name="strings">The message names. A client uses those of its server.</param>
    /// <param name="transport">Delivers the messages.</param>
    /// <param name="players">The players.</param>
    /// <param name="geometry">The vectors and angles.</param>
    /// <param name="entities">The entities, which user messages refer to.</param>
    /// <param name="metaTables">The registry that receives the types.</param>
    /// <param name="realm">The side scripts run on.</param>
    public NetworkLibrary(
        NetworkStringTable strings,
        INetworkTransport transport,
        PlayerManager players,
        GeometryLibrary geometry,
        EntityManager entities,
        MetaTableRegistry metaTables,
        ScriptRealm realm)
    {
        ArgumentNullException.ThrowIfNull(strings);
        ArgumentNullException.ThrowIfNull(transport);
        ArgumentNullException.ThrowIfNull(players);
        ArgumentNullException.ThrowIfNull(geometry);
        ArgumentNullException.ThrowIfNull(entities);
        ArgumentNullException.ThrowIfNull(metaTables);

        _strings = strings;
        _isServer = realm == ScriptRealm.Server;
        var reader = _isServer ? null : new UserMessageReaderType(metaTables, entities, geometry, _events);
        Endpoint = new NetworkEndpoint(_state, _events, reader);
        ILuaLibrary userMessages = _isServer
            ? new UserMessageFunctions(transport, players, geometry)
            : reader!;
        _parts =
        [
            new NetworkStringFunctions(strings, realm),
            new MessageFunctions(_state, strings),
            new WriteFunctions(_state, geometry),
            new ReadFunctions(_state, geometry),
            _isServer ? new ServerSendFunctions(_state, transport, players) : new ClientSendFunctions(_state, transport),
            userMessages,
        ];
        if (_isServer)
        {
            _parts = [new RecipientFilterType(metaTables, players), .. _parts];
        }
    }

    /// <summary>Receives the messages of the other side.</summary>
    public NetworkEndpoint Endpoint { get; }

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _events.Install(context);
        _state.Clear();
        if (_isServer)
        {
            _strings.Clear();
        }

        foreach (var part in _parts)
        {
            part.Install(context);
        }

        EmbeddedScripts.Run(context, typeof(NetworkLibrary).Assembly, _scripts);
    }
}
