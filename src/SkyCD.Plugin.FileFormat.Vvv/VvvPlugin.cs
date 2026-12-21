using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.Vvv.Import;
using SkyCD.Plugin.FileFormat.Vvv.Parsing;

namespace SkyCD.Plugin.FileFormat.Vvv;

/// <summary>
/// File format capability plugin for importing VVV (Virtual Volumes View)
/// CSV/TSV exports (read-only).
/// </summary>
public sealed class VvvPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public VvvPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(VvvPlugin).Assembly,
            "SkyCD.Plugin.FileFormat.Vvv.Translations."));
    }

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "vvv",
            DisplayName: "VVV Export (*.csv)",
            Extensions: [".csv", ".txt", ".tsv"],
            MimeTypes: ["text/csv", "text/tab-separated-values", "text/plain"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a VVV export
    /// with headers. Headerless VVV exports are not auto-claimed but remain
    /// importable by explicit format selection. Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            return VvvRecognizer.IsVvvExport(stream);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);
        var parsed = await VvvParser.ParseAsync(stream, cancellationToken);
        var document = VvvHierarchyBuilder.Compose(parsed, Path.GetFileNameWithoutExtension(sourcePath));
        metadata["importSummary"] = document.Summary;
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return VvvRecordProjection.FromRow(row);
        }
    }
}
