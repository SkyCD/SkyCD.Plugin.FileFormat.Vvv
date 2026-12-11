using System.Linq;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.FileFormat.Vvv.Tests;

public sealed class PluginAssemblyTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void AssemblyExposesTheReaderAndRegistersImportErrorTranslations(string culture)
    {
        Assert.Single(typeof(VvvPlugin).GetConstructors());
        var registry = new RecordingTranslationRegistry();
        var reader = Assert.IsAssignableFrom<IFileReader>(new VvvPlugin(registry));
        Assert.False(reader.SupportedFormat.CanWrite);
        Assert.IsNotAssignableFrom<IFileWriter>(reader);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var exceptionTypes = typeof(VvvPlugin).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.Namespace == "SkyCD.Plugin.FileFormat.Vvv.Exceptions").ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, type =>
        {
            var key = ExceptionTranslationKey.FromType(type);
            Assert.Contains($"            {key[(key.LastIndexOf('.') + 1)..]}: \"", yaml);
        });
    }
}
