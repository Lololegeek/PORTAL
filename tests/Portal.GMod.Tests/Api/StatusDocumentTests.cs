using Portal.GMod.API.Catalog;

namespace Portal.GMod.Tests.Api;

public sealed class StatusDocumentTests
{
    /// <summary>The published table is written by hand, so this keeps it in step with the catalog.</summary>
    [Fact]
    public async Task Status_document_lists_every_catalog_entry()
    {
        var document = await File.ReadAllLinesAsync(
            Path.Combine(AppContext.BaseDirectory, "status.md"),
            TestContext.Current.CancellationToken);

        var rows = document.Where(line => line.StartsWith("| `", StringComparison.Ordinal));

        Assert.Equal(ApiCatalog.Default.Entries.Select(ToRow), rows);
    }

    private static string ToRow(ApiEntry entry)
    {
        var status = entry.Status switch
        {
            ApiStatus.NotStarted => "Not started",
            ApiStatus.InDevelopment => "In development",
            ApiStatus.Partial => "Partially implemented",
            ApiStatus.Implemented => "Implemented",
            ApiStatus.Tested => "Tested",
            ApiStatus.ReferenceCompatible => "Reference compatible",
            _ => throw new InvalidOperationException($"Unknown status {entry.Status}."),
        };
        return $"| `{entry.Name}` | {status} | {entry.Notes ?? "-"} |";
    }
}
