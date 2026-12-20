using Portal.GMod.Commands.Commands;
using Portal.GMod.Commands.Variables;
using Portal.GMod.Entities;
using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.GMod.Types.MetaTables;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands;

/// <summary>Provides console variables and console commands. Install it after the entities.</summary>
public sealed class CommandLibrary : ILuaLibrary
{
    private static readonly string[] _scripts = ["cvars.lua", "concommand.lua"];

    private readonly EngineEvents _events = new();
    private readonly ConsoleVariableFunctions _variableFunctions;
    private readonly CommandFunctions _commandFunctions;

    /// <summary>Creates the library.</summary>
    /// <param name="registry">The registry that receives the <c>ConVar</c> type.</param>
    /// <param name="scheduler">The scheduler that owns the virtual clock.</param>
    /// <param name="entities">The entities and players.</param>
    /// <param name="realm">The side scripts run on.</param>
    public CommandLibrary(
        MetaTableRegistry registry,
        TimerScheduler scheduler,
        EntityLibrary entities,
        ScriptRealm realm)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(scheduler);
        ArgumentNullException.ThrowIfNull(entities);

        Variables = new ConsoleVariableTable(_events);
        Console = new CommandConsole(Variables, _events, entities, scheduler);
        _variableFunctions = new ConsoleVariableFunctions(Variables, new ConsoleVariableType(registry), realm);
        _commandFunctions = new CommandFunctions(Console, entities, realm);
    }

    /// <summary>The console variables.</summary>
    public ConsoleVariableTable Variables { get; }

    /// <summary>Runs commands.</summary>
    public CommandConsole Console { get; }

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _events.Install(context);
        Variables.Reset();
        Console.Install(context);
        _variableFunctions.Install(context);
        _commandFunctions.Install(context);
        EmbeddedScripts.Run(context, typeof(CommandLibrary).Assembly, _scripts);
    }
}
