using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Portal.GMod.API.Catalog;

/// <summary>The list of Garry's Mod functions PORTAL knows about.</summary>
public sealed class ApiCatalog
{
    private const string ResourceName = "gmod-api-catalog.json";

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private static readonly Lazy<ApiCatalog> _default = new(LoadEmbedded);

    private readonly Dictionary<string, ApiEntry> _entries;

    private ApiCatalog(IEnumerable<ApiEntry> entries) =>
        _entries = entries.ToDictionary(entry => entry.Name, StringComparer.Ordinal);

    /// <summary>The catalog shipped with PORTAL.</summary>
    public static ApiCatalog Default => _default.Value;

    /// <summary>Every entry, sorted by name.</summary>
    public IEnumerable<ApiEntry> Entries => _entries.Values.OrderBy(entry => entry.Name, StringComparer.Ordinal);

    /// <summary>Finds a function. Names are case-sensitive, as in Lua.</summary>
    /// <param name="name">The function name.</param>
    /// <param name="entry">The entry, or <see langword="null"/>.</param>
    public bool TryGet(string name, [NotNullWhen(true)] out ApiEntry? entry) => _entries.TryGetValue(name, out entry);

    private static ApiCatalog LoadEmbedded()
    {
        using var stream = typeof(ApiCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is missing.");
        var entries = JsonSerializer.Deserialize<ApiEntry[]>(stream, _jsonOptions)
            ?? throw new InvalidOperationException("The API catalog is empty.");
        return new ApiCatalog(entries);
    }
}
