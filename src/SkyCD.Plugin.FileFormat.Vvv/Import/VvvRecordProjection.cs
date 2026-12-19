using System;
using SkyCD.SDK.Models;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.Plugin.FileFormat.Vvv.Import;

internal static class VvvRecordProjection
{
    public static CatalogItem FromRow(Dictionary<string, object?> row) =>
        new((string)row["nodeId"]!, (string)row["name"]!,
            Enum.Parse<CatalogItemKind>((string)row["kind"]!, ignoreCase: true))
        {
            ParentId = (string?)row["parentId"],
            Size = (long)row["sizeBytes"]!,
            Properties = new SkyCD.SDK.Properties.PropertiesCollection((IReadOnlyDictionary<string, object?>)row["properties"]!)
        };
}
