using Portal.GMod.Commands.Variables;
using Portal.GMod.Entities;
using Portal.GMod.Entities.Model;
using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands.Commands;

/// <summary>Runs commands typed in a console. They change variables or call the functions of scripts.</summary>
public sealed class CommandConsole
{
    private readonly HashSet<string> _commands = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConsoleVariableTable _variables;
    private readonly EngineEvents _events;
    private readonly EntityLibrary _entities;
    private readonly TimerScheduler _scheduler;
    private ILuaExecutionContext? _context;

    internal CommandConsole(
        ConsoleVariableTable variables,
        EngineEvents events,
        EntityLibrary entities,
        TimerScheduler scheduler)
    {
        _variables = variables;
        _events = events;
        _entities = entities;
        _scheduler = scheduler;
    }

    /// <summary>Runs a command at once. Call it while the runtime executes. Lua errors are reported.</summary>
    /// <param name="command">The command.</param>
    /// <param name="player">The player who typed it, or <see langword="null"/> for the console of the server.</param>
    public void Run(CommandLine command, GamePlayer? player = null)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (_commands.Contains(command.Name))
        {
            RunScriptCommand(command, player);
        }
        else if (player is null && _variables.TryGet(command.Name, out var variable))
        {
            if (command.Arguments.Count > 0)
            {
                _variables.Set(variable, command.Arguments[0]);
            }
            else
            {
                _context!.WriteLine($"\"{variable.Name}\" = \"{variable.Value}\" ( def. \"{variable.Default}\" )");
            }
        }
        else
        {
            _context!.WriteLine($"Unknown command: {command.Name}");
        }
    }

    /// <summary>Runs commands on the next tick, in order.</summary>
    /// <param name="commands">The commands.</param>
    /// <param name="player">The player who typed them, or <see langword="null"/> for the console of the server.</param>
    internal void Schedule(IReadOnlyList<CommandLine> commands, GamePlayer? player = null)
    {
        var script = _context!.CurrentScript;
        foreach (var command in commands)
        {
            _scheduler.CreateSimple(
                0,
                () =>
                {
                    if (player is null or { IsRemoved: false })
                    {
                        Run(command, player);
                    }

                    return true;
                },
                script);
        }
    }

    /// <summary>Adds a command whose function is in the <c>concommand</c> library.</summary>
    internal void Add(string name) => _commands.Add(name);

    internal void Install(ILuaExecutionContext context)
    {
        _context = context;
        _commands.Clear();
    }

    private void RunScriptCommand(CommandLine command, GamePlayer? player)
    {
        var arguments = _context!.CreateTable();
        for (var i = 0; i < command.Arguments.Count; i++)
        {
            arguments[ScriptValue.FromNumber(i + 1)] = ScriptValue.FromText(command.Arguments[i]);
        }

        _events.CallLibrary(
            "concommand",
            "Run",
            _entities.GetValue(player),
            ScriptValue.FromText(command.Name),
            ScriptValue.FromTable(arguments),
            ScriptValue.FromText(command.ArgumentText));
    }
}
