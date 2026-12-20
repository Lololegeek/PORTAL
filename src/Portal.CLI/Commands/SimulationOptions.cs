using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary>The options of the commands that run scripts: where they run, for how long, and with which players.</summary>
internal sealed class SimulationOptions
{
    /// <summary>The number of players the Source engine supports.</summary>
    private const int MaxPlayers = 128;

    private readonly LimitOptions _limits = new();
    private readonly Option<ScriptRealm> _realm = RealmOption.Create();

    private readonly Option<string[]> _players = new("--player")
    {
        Description = "Name of a player who joins after the script. Repeat it for several players.",
    };

    private readonly Option<bool> _clients = new("--clients")
    {
        Description = "Also run the code of each player's client, and deliver net messages.",
    };

    private readonly Option<double> _advance = new("--advance")
    {
        Description = "Virtual seconds to let timers run after the script.",
    };

    private readonly Option<DirectoryInfo?> _dataDirectory = new("--data-dir")
    {
        Description = "Directory that the file library may change. By default, files stay in memory.",
    };

    private readonly Option<bool> _inProcess = new("--in-process")
    {
        Description = "Run without process isolation. Only for scripts you trust.",
    };

    public SimulationOptions()
    {
        _advance.Validators.Add(result =>
        {
            if (result.GetValueOrDefault<double>() is not (>= 0 and <= 1_000_000))
            {
                result.AddError("Option '--advance' must be between 0 and 1000000.");
            }
        });
        _players.Validators.Add(result =>
        {
            if (result.Tokens.Count > MaxPlayers)
            {
                result.AddError($"Option '--player' can be used {MaxPlayers} times at most.");
            }
        });
    }

    public void AddTo(Command command)
    {
        command.Options.Add(_realm);
        command.Options.Add(_players);
        command.Options.Add(_clients);
        command.Options.Add(_advance);
        command.Options.Add(_dataDirectory);
        command.Options.Add(_inProcess);
        _limits.AddTo(command);
        command.Validators.Add(result =>
        {
            if (result.GetValue(_clients) && result.GetValue(_realm) == ScriptRealm.Client)
            {
                result.AddError("Option '--clients' needs the server realm.");
            }
        });
    }

    /// <summary>Fills a request with the values of the options.</summary>
    public ScriptRequest Apply(ParseResult parseResult, ScriptRequest request) => request with
    {
        DataDirectory = CreateDataDirectory(parseResult.GetValue(_dataDirectory)),
        Realm = parseResult.GetValue(_realm),
        Players = parseResult.GetValue(_players) ?? [],
        SimulateClients = parseResult.GetValue(_clients),
        AdvanceSeconds = parseResult.GetValue(_advance),
        Limits = _limits.GetLimits(parseResult),
    };

    public IScriptExecutor CreateExecutor(ParseResult parseResult, CliServices services) =>
        parseResult.GetValue(_inProcess) ? services.CreateInProcessExecutor() : _limits.CreateSandbox(parseResult);

    private static string? CreateDataDirectory(DirectoryInfo? directory)
    {
        try
        {
            directory?.Create();
            return directory?.FullName;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CliException($"cannot create data directory: {exception.Message}");
        }
    }
}
