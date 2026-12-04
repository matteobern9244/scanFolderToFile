using System.IO.Compression;
using AwesomeAssertions;
using ScanFolderToFile.Core.Constants;
using ScanFolderToFile.Core.Services;
using ScanFolderToFile.Core.Tests.TestSupport;

namespace ScanFolderToFile.Core.Tests;

public sealed class ZipArchiveServiceTests
{
    [Fact]
    public async Task CreateZipAsync_WhenZipFolderIsInsideSourceFolder_CreatesValidArchiveWithoutSelfInclusion()
    {
        using var sourceDirectory = TestEnvironment.CreateTemporaryDirectory();
        Directory.CreateDirectory(Path.Combine(sourceDirectory.Path, "nested"));
        await File.WriteAllTextAsync(Path.Combine(sourceDirectory.Path, "alpha.txt"), "alpha-content", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(sourceDirectory.Path, "nested", "beta.txt"), "beta-content", TestContext.Current.CancellationToken);

        var appPaths = new MacAppPaths(sourceDirectory.Path);
        var zipFolder = appPaths.GetZipFolder(appPaths.GetDefaultOutputFolder());
        var service = new ZipArchiveService();

        var zipPath = await service.CreateZipAsync(sourceDirectory.Path, zipFolder, TestContext.Current.CancellationToken);

        File.Exists(zipPath).Should().BeTrue();
        using var archive = ZipFile.OpenRead(zipPath);
        var entryNames = archive.Entries.Select(entry => entry.FullName).ToArray();
        entryNames.Should().Contain("alpha.txt");
        entryNames.Should().Contain("nested/beta.txt");
        entryNames.Should().NotContain(name => name.EndsWith(AppStrings.Files.OutputZipFileName, StringComparison.OrdinalIgnoreCase));
        entryNames.Should().NotContain(name => name.StartsWith($"{AppStrings.Files.ContentDirectoryName}/{AppStrings.Files.ZipDirectoryName}", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateZipAsync_WhenZipFolderEqualsSourceFolder_CreatesValidArchiveWithoutSelfInclusion()
    {
        using var sourceDirectory = TestEnvironment.CreateTemporaryDirectory();
        await File.WriteAllTextAsync(Path.Combine(sourceDirectory.Path, "alpha.txt"), "alpha-content", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(sourceDirectory.Path, AppStrings.Files.OutputZipFileName), "stale-zip", TestContext.Current.CancellationToken);
        var service = new ZipArchiveService();

        var zipPath = await service.CreateZipAsync(sourceDirectory.Path, sourceDirectory.Path, TestContext.Current.CancellationToken);

        File.Exists(zipPath).Should().BeTrue();
        using var archive = ZipFile.OpenRead(zipPath);
        var entryNames = archive.Entries.Select(entry => entry.FullName).ToArray();
        entryNames.Should().ContainSingle().Which.Should().Be("alpha.txt");
    }

    [Fact]
    public async Task CreateZipAsync_WhenSourceFolderDoesNotExist_ThrowsDirectoryNotFoundException()
    {
        using var outputDirectory = TestEnvironment.CreateTemporaryDirectory();
        var missingSource = Path.Combine(outputDirectory.Path, "missing-source");
        var service = new ZipArchiveService();

        var action = async () => await service.CreateZipAsync(missingSource, outputDirectory.Path, TestContext.Current.CancellationToken);

        await action.Should().ThrowAsync<DirectoryNotFoundException>();
    }

    [Fact]
    public async Task CreateZipAsync_WhenZipFolderInsideSourceAlreadyContainsFiles_ExcludesZipFolder()
    {
        using var sourceDirectory = TestEnvironment.CreateTemporaryDirectory();
        await File.WriteAllTextAsync(Path.Combine(sourceDirectory.Path, "alpha.txt"), "alpha-content", TestContext.Current.CancellationToken);
        var zipFolder = Path.Combine(sourceDirectory.Path, AppStrings.Files.ContentDirectoryName, AppStrings.Files.ZipDirectoryName);
        Directory.CreateDirectory(zipFolder);
        await File.WriteAllTextAsync(Path.Combine(zipFolder, AppStrings.Files.OutputZipFileName), "stale-zip", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(zipFolder, "other.zip"), "other-archive", TestContext.Current.CancellationToken);
        var service = new ZipArchiveService();

        var zipPath = await service.CreateZipAsync(sourceDirectory.Path, zipFolder, TestContext.Current.CancellationToken);

        File.Exists(zipPath).Should().BeTrue();
        using var archive = ZipFile.OpenRead(zipPath);
        var entryNames = archive.Entries.Select(entry => entry.FullName).ToArray();
        entryNames.Should().ContainSingle().Which.Should().Be("alpha.txt");
    }
}
