using Portal.GMod.Entities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Commands.Commands;

/// <summary>Provides the functions that run commands. They wait for the next tick.</summary>
internal sealed class CommandFunctions(CommandConsole console, EntityLibrary entities, ScriptRealm realm) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("AddConsoleCommand", arguments =>
        {
            console.Add(LuaText.Decode(arguments.GetString(0)));
            return [];
        });
        context.Register("RunConsoleCommand", arguments =>
        {
            var words = arguments.From(0).Select((_, index) => LuaText.Decode(arguments.GetString(index))).ToArray();
            console.Schedule([CommandLine.Create(LuaText.Decode(arguments.GetString(0)), words[1..])]);
            return [];
        });

        if (realm == ScriptRealm.Server)
        {
            context.Register("game.ConsoleCommand", arguments =>
            {
                console.Schedule(CommandLine.Parse(LuaText.Decode(arguments.GetString(0))));
                return [];
            });
        }

        // On the server, the command goes through the console of the player and comes back.
        entities.AddPlayerMethod("ConCommand", (player, arguments) =>
        {
            var commands = CommandLine.Parse(LuaText.Decode(arguments.GetString(1)));
            console.Schedule(commands, realm == ScriptRealm.Server ? player : null);
            return [];
        });
    }
}
