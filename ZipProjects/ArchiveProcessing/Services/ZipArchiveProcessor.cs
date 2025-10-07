using System.IO.Compression;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ArchiveProcessing.Services;

public class ZipArchiveProcessor : IArchiveProcessor
{
    private readonly IFileRepository _fileRepository;
    private readonly ILogger<ZipArchiveProcessor> _logger;
    private readonly string _tempDirectory;

    public ZipArchiveProcessor(IFileRepository fileRepository, ILogger<ZipArchiveProcessor> logger)
    {
        _fileRepository = fileRepository;
        _logger = logger;

        _tempDirectory = Path.Combine(Path.GetTempPath(), "archives");
        
        Directory.CreateDirectory(_tempDirectory);
    }

    public async Task<string> CreateArchiveAsync(ArchiveTask task, CancellationToken cancellationToken = default)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        var archiveFileName = $"{task.Id}.zip";
        var archivePath = Path.Combine(_tempDirectory, archiveFileName);

        try
        {
            using (var zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.Write))
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                foreach (var fileName in task.FileNames)
                {
                    await AddFileToArchiveAsync(archive, fileName, cancellationToken);
                }
            }

            var fileInfo = new FileInfo(archivePath);
            if (fileInfo.Exists && fileInfo.Length > 0)
            {
                return archivePath;
            }
            else
            {
                throw new IOException($"Failed to create archive for task {task.Id}");
            }
        }
        catch (Exception ex)
        {
            CleanupFailedArchive(archivePath);
            throw;
        }
    }

    private async Task AddFileToArchiveAsync(ZipArchive archive, string fileName, CancellationToken cancellationToken)
    {
        var file = await _fileRepository.GetByNameAsync(fileName, cancellationToken);
        if (file is null)
        {
            throw new FileNotFoundException($"File '{fileName}' not found in storage");
        }
        
        if (!File.Exists(file.Path))
        {
            throw new FileNotFoundException($"Physical file not found at path: {file.Path}");
        }

        try
        {
            var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
            using (var entryStream = entry.Open())
            using (var fileStream = new FileStream(file.Path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await fileStream.CopyToAsync(entryStream, cancellationToken);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add file {FileName} to archive", fileName);
            throw;
        }
    }

    private void CleanupFailedArchive(string archivePath)
    {
        try
        {
            if (File.Exists(archivePath))
            {
                File.Delete(archivePath);
                _logger.LogDebug("Cleaned up failed archive: {ArchivePath}", archivePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to clean up archive file: {ArchivePath}", archivePath);
        }
    }
}