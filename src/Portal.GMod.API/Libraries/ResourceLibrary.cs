using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>
/// Provides the <c>resource</c> library, which lists the files and Workshop items that clients download. The list is
/// kept for the host. Nothing is sent.
/// </summary>
internal sealed class ResourceLibrary(ScriptRealm realm) : ILuaLibrary
{
    private readonly List<string> _files = [];
    private readonly List<string> _workshopItems = [];

    /// <summary>The files, in the order they were added, without duplicates.</summary>
    public IReadOnlyList<string> Files => _files;

    /// <summary>The Workshop identifiers.</summary>
    public IReadOnlyList<string> WorkshopItems => _workshopItems;

    public void Install(ILuaExecutionContext context)
    {
        _files.Clear();
        _workshopItems.Clear();
        if (realm != ScriptRealm.Server)
        {
            return;
        }

        foreach (var name in (string[])["resource.AddFile", "resource.AddSingleFile"])
        {
            context.Register(name, arguments => Add(_files, arguments));
        }

        context.Register("resource.AddWorkshop", arguments => Add(_workshopItems, arguments));
    }

    private static ScriptValue[] Add(List<string> list, HostCallArguments arguments)
    {
        var value = LuaText.Decode(arguments.GetString(0));
        if (!list.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            list.Add(value);
        }

        return [];
    }
}
