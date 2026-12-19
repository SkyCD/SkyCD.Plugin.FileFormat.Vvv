using SkyCD.Testing;
using System.Collections.Generic;
using SkyCD.SDK.Models;
using System.Linq;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.Plugin.FileFormat.Vvv.Exceptions;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;
using SkyCD.Plugin.FileFormat.Vvv.Models;

namespace SkyCD.Plugin.FileFormat.Vvv.Tests;

public sealed class VvvDetectionTests
{
    private readonly VvvPlugin plugin = new(new RecordingTranslationService());

    private async Task<(IReadOnlyList<CatalogItem> Rows, VvvImportSummary Summary)> ReadFixtureAsync(string fileName)
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Vvv", fileName);
        using var result = new InMemoryCatalogRepository();
        await plugin.ReadAsync(fixturePath, result);
        var rows = await result.Items.GetAll().ToListAsync();
        return (rows, Assert.IsType<VvvImportSummary>(result.Properties["importSummary"]));
    }

    [Fact]
    public void SupportedFormat_HasExpectedMetadata()
    {
        var format = plugin.SupportedFormat;

        Assert.Equal("vvv", format.FormatId);
        Assert.Equal("VVV Export (*.csv)", format.DisplayName);
        Assert.Contains(".csv", format.Extensions);
        Assert.Contains(".txt", format.Extensions);
        Assert.True(format.CanRead);
        Assert.False(format.CanWrite);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForPhysicalHeaders()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Vvv", "physical-comma.csv");
        using var stream = File.OpenRead(fixturePath);

        Assert.True(plugin.CanHandleContent(stream, "export.csv"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForVirtualHeaders()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Vvv", "virtual-comma.csv");
        using var stream = File.OpenRead(fixturePath);

        Assert.True(plugin.CanHandleContent(stream, "virtual.csv"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForHeaderlessExport()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Vvv", "physical-tab.tsv");
        using var stream = File.OpenRead(fixturePath);

        Assert.False(plugin.CanHandleContent(stream, "notabs.csv"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForGenericCsv()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(
            "NodeId,ParentId,Kind,Name,SizeBytes\r\n1,,media,Root,0\r\n"));

        Assert.False(plugin.CanHandleContent(stream, "catalog.csv"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForNonCsv()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("<collection><item /></collection>"));

        Assert.False(plugin.CanHandleContent(stream, "collection.xml"));
    }

    [Fact]
    public async Task ReadAsync_PhysicalExportReturnsRows()
    {
        var (rows, summary) = await ReadFixtureAsync("physical-comma.csv");

        Assert.Equal(8, rows.Count);
        Assert.Equal(2, rows.Count(row => row.Kind == CatalogItemKind.Media));
        Assert.Equal(VvvExportScope.Physical, summary.Scope);
        Assert.Equal(',', summary.Delimiter);
        Assert.True(summary.HasHeader);
        Assert.Equal(2, summary.Volumes);
        Assert.Equal(3, summary.Files);
        Assert.Equal(0, summary.SkippedRows);
    }

    [Fact]
    public async Task ReadAsync_HeaderlessExportSucceedsByExplicitSelection()
    {
        var (_, summary) = await ReadFixtureAsync("physical-tab.tsv");

        Assert.False(summary.HasHeader);
        Assert.Equal(2, summary.Files);
    }

    [Fact]
    public async Task ReadAsync_VirtualExportKeepsActualRoots()
    {
        var (rows, summary) = await ReadFixtureAsync("virtual-comma.csv");

        Assert.Contains(rows, row => row.Name == "D:" && row.ParentId is null);
        Assert.Contains(rows, row => row.Name == "E:" && row.ParentId is null);
        Assert.DoesNotContain(rows, row => row.Name == "virtual-comma");
        Assert.Equal(VvvExportScope.Virtual, summary.Scope);
    }

    [Fact]
    public Task ReadAsync_AmbiguousExportPreservesTheParserError() =>
        Assert.ThrowsAsync<VvvAmbiguousFormatException>(() => ReadFixtureAsync("ambiguous.csv"));
}
