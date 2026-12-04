using System.IO.Compression;
using ScanFolderToFile.Core.Abstractions;
using ScanFolderToFile.Core.Constants;

namespace ScanFolderToFile.Core.Services;

public sealed class ZipArchiveService : IArchiveService
{
    public Task<string> CreateZipAsync(string sourceFolder, string zipFolder, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var fullSourceFolder = NormalizeDirectoryPath(sourceFolder);
        var fullZipFolder = NormalizeDirectoryPath(zipFolder);
        var outputPath = Path.Combine(zipFolder, AppStrings.Files.OutputZipFileName);
        var fullOutputPath = Path.GetFullPath(outputPath);
        var zipFolderPrefix = fullZipFolder + Path.DirectorySeparatorChar;
        var excludeZipFolder = fullZipFolder.StartsWith(fullSourceFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        var tempZipPath = Path.Combine(
            Path.GetTempPath(),
            string.Concat(Guid.NewGuid().ToString(), Path.GetExtension(AppStrings.Files.OutputZipFileName)));

        try
        {
            using (var archive = ZipFile.Open(tempZipPath, ZipArchiveMode.Create))
            {
                foreach (var filePath in SourceFileEnumeration.EnumerateFiles(fullSourceFolder))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var fullFilePath = Path.GetFullPath(filePath);
                    if (ShouldExcludeFile(fullFilePath, fullOutputPath, zipFolderPrefix, excludeZipFolder))
                    {
                        continue;
                    }

                    var entryName = Path.GetRelativePath(fullSourceFolder, fullFilePath).Replace('\\', '/');
                    archive.CreateEntryFromFile(fullFilePath, entryName, CompressionLevel.SmallestSize);
                }
            }

            Directory.CreateDirectory(zipFolder);
            File.Move(tempZipPath, outputPath, overwrite: true);
            return Task.FromResult(outputPath);
        }
        finally
        {
            if (File.Exists(tempZipPath))
            {
                File.Delete(tempZipPath);
            }
        }
    }

    private static string NormalizeDirectoryPath(string path)
    {
        return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    private static bool ShouldExcludeFile(string filePath, string outputPath, string zipFolderPrefix, bool excludeZipFolder)
    {
        return string.Equals(filePath, outputPath, StringComparison.OrdinalIgnoreCase)
            || (excludeZipFolder && filePath.StartsWith(zipFolderPrefix, StringComparison.OrdinalIgnoreCase));
    }
}
