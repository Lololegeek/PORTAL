using Portal.GMod.API.Modules;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides <c>AddCSLuaFile</c>, which lists the files that clients need. It does nothing on a client.</summary>
internal sealed class ClientFileLibrary(ScriptRealm realm, ILuaModuleResolver? resolver, FileTracker files)
    : ILuaLibrary
{
    private readonly List<string> _names = [];

    /// <summary>The files in the order they were added, without duplicates.</summary>
    public IReadOnlyList<string> Names => _names;

    public void Install(ILuaExecutionContext context)
    {
        _names.Clear();
        context.Register("AddCSLuaFile", arguments =>
        {
            if (realm == ScriptRealm.Server)
            {
                Add(context, arguments);
            }

            return [];
        });
    }

    private void Add(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var current = files.GetCurrent(context);
        if (arguments[0].IsNil)
        {
            AddName(current);
            return;
        }

        var path = LuaText.Decode(arguments.GetString(0));
        var module = resolver?.Resolve(path, current);
        if (module is null)
        {
            ReportError(context, path, "file not found");
        }
        else if (module.Source.Length == 0)
        {
            ReportError(context, path, "file is empty");
        }
        else
        {
            AddName(module.Name);
        }
    }

    private void AddName(string? name)
    {
        if (name is not null && !_names.Contains(name, StringComparer.Ordinal))
        {
            _names.Add(name);
        }
    }

    private static void ReportError(ILuaExecutionContext context, string path, string reason) =>
        context.ReportError(new LuaError(LuaErrorKind.Runtime, $"couldn't send file '{path}' to clients: {reason}"));
}
