using SkyCD.Plugin.FileFormat.Vvv.Import;
using SkyCD.Plugin.FileFormat.Vvv.Models;
using Xunit;

namespace SkyCD.Plugin.FileFormat.Vvv.Tests;

public sealed class VvvBackupHierarchyTests
{
    [Fact]
    public void VirtualFoldersKeepTheirActualParentsWithoutAContainer()
    {
        var snapshot = new VvvBackupSnapshot { SchemaVersion = 1 };
        snapshot.VirtualPaths.Add(new VvvBackupVirtualPath(1, "First", null, null));
        snapshot.VirtualPaths.Add(new VvvBackupVirtualPath(2, "Child", 1, null));
        snapshot.VirtualPaths.Add(new VvvBackupVirtualPath(3, "Second", null, null));
        snapshot.Files.Add(new VvvBackupFile(10, "photo.jpg", 12, "jpg", null, null, null, null));
        snapshot.VirtualFiles.Add(new VvvBackupVirtualFile(10, 2, 10, null));

        var rows = VvvBackupHierarchyBuilder.Build(snapshot, "fixture").Rows;

        Assert.Equal(4, rows.Count);
        var first = Assert.Single(rows, row => (string)row["name"]! == "First");
        var child = Assert.Single(rows, row => (string)row["name"]! == "Child");
        var second = Assert.Single(rows, row => (string)row["name"]! == "Second");
        var file = Assert.Single(rows, row => (string)row["name"]! == "photo.jpg");
        Assert.Null(first["parentId"]);
        Assert.Null(second["parentId"]);
        Assert.Equal(first["nodeId"], child["parentId"]);
        Assert.Equal(child["nodeId"], file["parentId"]);
    }
}
