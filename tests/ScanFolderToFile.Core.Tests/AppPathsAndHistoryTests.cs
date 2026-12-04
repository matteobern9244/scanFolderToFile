using AwesomeAssertions;
using ScanFolderToFile.Core.Constants;
using ScanFolderToFile.Core.Models;
using ScanFolderToFile.Core.Services;
using ScanFolderToFile.Core.Tests.TestSupport;

namespace ScanFolderToFile.Core.Tests;

public sealed class AppPathsAndHistoryTests
{
    [Fact]
    public void GetDefaultOutputFolder_CreatesContentDirectoryInsideDocuments()
    {
        using var documentsDirectory = TestEnvironment.CreateTemporaryDirectory();
        var paths = new MacAppPaths(documentsDirectory.Path);

        var outputDirectory = paths.GetDefaultOutputFolder();

        outputDirectory.Should().Be(Path.Combine(documentsDirectory.Path, AppStrings.Files.ContentDirectoryName));
        Directory.Exists(outputDirectory).Should().BeTrue();
        Directory.Exists(paths.GetZipFolder(outputDirectory)).Should().BeTrue();
        File.Exists(paths.GetHistoryFilePath(outputDirectory)).Should().BeFalse();
        paths.GetSettingsFilePath().Should().Be(Path.Combine(outputDirectory, AppStrings.Files.SettingsFileName));
    }

    [Fact]
    public async Task ReadAsync_WhenHistoryIsMissing_ReturnsEmptyList()
    {
        using var outputDirectory = TestEnvironment.CreateTemporaryDirectory();
        var paths = new MacAppPaths(outputDirectory.Path);
        var historyStore = new JsonHistoryStore();

        var entries = await historyStore.ReadAsync(
            paths.GetHistoryFilePath(paths.GetDefaultOutputFolder()),
            TestContext.Current.CancellationToken);

        entries.Should().BeEmpty();
    }

    [Fact]
    public async Task AppendAsync_ThenReadAsync_ReturnsEntriesSortedByDateDescending()
    {
        using var outputDirectory = TestEnvironment.CreateTemporaryDirectory();
        var paths = new MacAppPaths(outputDirectory.Path);
        var historyStore = new JsonHistoryStore();
        var historyPath = paths.GetHistoryFilePath(paths.GetDefaultOutputFolder());
        var olderEntry = new HistoryEntry
        {
            FileName = "first.txt",
            Extension = "txt",
            CreatedAt = new DateTime(2024, 1, 1, 8, 0, 0, DateTimeKind.Local)
        };
        var newerEntry = new HistoryEntry
        {
            FileName = "second.pdf",
            Extension = "pdf",
            CreatedAt = new DateTime(2024, 1, 2, 8, 0, 0, DateTimeKind.Local)
        };

        await historyStore.AppendAsync(historyPath, olderEntry, TestContext.Current.CancellationToken);
        await historyStore.AppendAsync(historyPath, newerEntry, TestContext.Current.CancellationToken);
        var entries = await historyStore.ReadAsync(historyPath, TestContext.Current.CancellationToken);

        entries.Select(entry => entry.FileName).Should().ContainInOrder("second.pdf", "first.txt");
    }

    [Fact]
    public async Task ReadAsync_WhenHistoryIsCorrupted_ThrowsInvalidDataException()
    {
        using var outputDirectory = TestEnvironment.CreateTemporaryDirectory();
        var paths = new MacAppPaths(outputDirectory.Path);
        var historyPath = paths.GetHistoryFilePath(paths.GetDefaultOutputFolder());
        await File.WriteAllTextAsync(historyPath, "{not-valid-json", TestContext.Current.CancellationToken);
        var historyStore = new JsonHistoryStore();

        var action = async () => await historyStore.ReadAsync(historyPath, TestContext.Current.CancellationToken);

        await action.Should().ThrowAsync<InvalidDataException>();
    }
}
