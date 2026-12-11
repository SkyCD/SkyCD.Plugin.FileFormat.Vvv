using SkyCD.SDK.Capabilities.Catalog;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.Plugin.FileFormat.Vvv.Exceptions;
using SkyCD.Plugin.FileFormat.Vvv.Import;
using SkyCD.Plugin.FileFormat.Vvv.Parsing;

namespace SkyCD.Plugin.FileFormat.Vvv;

/// <summary>
/// Read-only import of VVV (Virtual Volumes View) logical backups
/// (<c>*.vvvbk</c>). The backup is restored with a private Firebird 5
/// embedded engine into a bounded temporary workspace; the source file and
/// any existing catalog are never modified.
/// </summary>
public sealed class VvvBackupPlugin : IFileReader
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "vvv-backup",
            DisplayName: "VVV Backup (*.vvvbk)",
            Extensions: [".vvvbk"],
            MimeTypes: ["application/octet-stream", "application/x-firebird"],
            CanRead: true,
            CanWrite: false);

    public FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        return new FileReadResult(ReadRecordsAsync(sourcePath, metadata, cancellationToken), metadata);
    }

    private static async IAsyncEnumerable<CatalogRecord> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);
        var engine = VvvBackupEngineLocator.Resolve();
        using var workspace = await VvvBackupWorkspace.CreateAsync(engine, stream, cancellationToken);
        var snapshot = await Task.Run(() => VvvBackupReader.Read(workspace, cancellationToken), cancellationToken);
        var document = VvvBackupHierarchyBuilder.Build(snapshot, Path.GetFileName(sourcePath));
        metadata["importSummary"] = document.Summary;
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return VvvRecordProjection.FromRow(row);
        }
    }
}
