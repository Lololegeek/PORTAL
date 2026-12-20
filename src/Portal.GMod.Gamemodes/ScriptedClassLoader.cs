using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>Loads the files that define scripted entities and weapons.</summary>
internal sealed class ScriptedClassLoader(IScriptFiles files, EngineEvents events, ScriptRealm realm)
{
    private readonly string[] _entryFiles = [realm == ScriptRealm.Server ? "init.lua" : "cl_init.lua", "shared.lua"];

    /// <summary>Loads the weapons and the entities below a directory. Errors are reported.</summary>
    /// <param name="context">The environment.</param>
    /// <param name="root">The directory, which ends with a slash unless it is empty.</param>
    public void Load(ILuaExecutionContext context, string root)
    {
        LoadClasses(context, $"{root}weapons", "SWEP", "weapons", CreateWeapon);
        LoadClasses(context, $"{root}entities", "ENT", "scripted_ents", (_, _) => { });
    }

    private void LoadClasses(
        ILuaExecutionContext context,
        string directory,
        string global,
        string library,
        Action<ILuaExecutionContext, ILuaTable> prepare)
    {
        foreach (var (name, path) in FindClasses(directory))
        {
            var members = context.CreateTable();
            members[ScriptValue.FromText("Folder")] = ScriptValue.FromText($"{directory[(directory.LastIndexOf('/') + 1)..]}/{name}");
            prepare(context, members);
            context.SetGlobal(global, ScriptValue.FromTable(members));
            if (events.TryRun(() => files.Run(context, path)))
            {
                events.CallLibrary(library, "Register", context.GetGlobal(global), ScriptValue.FromText(name));
            }

            context.SetGlobal(global, ScriptValue.Nil);
        }
    }

    /// <summary>A class is either a file or a directory with an entry file.</summary>
    private IEnumerable<(string Name, string Path)> FindClasses(string directory)
    {
        foreach (var name in files.ListDirectories(directory))
        {
            var path = _entryFiles.Select(file => $"{directory}/{name}/{file}").FirstOrDefault(files.Exists);
            if (path is not null)
            {
                yield return (name.ToLowerInvariant(), path);
            }
        }

        foreach (var file in files.ListFiles(directory))
        {
            yield return (Path.GetFileNameWithoutExtension(file).ToLowerInvariant(), $"{directory}/{file}");
        }
    }

    private static void CreateWeapon(ILuaExecutionContext context, ILuaTable weapon)
    {
        weapon[ScriptValue.FromText("Base")] = ScriptValue.FromText("weapon_base");
        weapon[ScriptValue.FromText("Primary")] = ScriptValue.FromTable(context.CreateTable());
        weapon[ScriptValue.FromText("Secondary")] = ScriptValue.FromTable(context.CreateTable());
    }
}
