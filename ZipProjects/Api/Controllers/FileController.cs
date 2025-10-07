using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FileController : ControllerBase
{
    private readonly ILogger<FileController> _logger;
    private readonly IArchiveService _archiveService;
    
    public FileController(ILogger<FileController> logger, IArchiveService archiveService)
    {
        _logger = logger;
        _archiveService = archiveService;
    }

    [HttpGet("files")]
    public async Task<IActionResult> GetFiles(CancellationToken cancellationToken)
    {
        var files = await _archiveService.GetFilesListAsync(cancellationToken);

        var result  = files.Select(f => f.Name);

        return Ok(result);
    }

    [HttpPost("archive")]
    public async Task<IActionResult> CreateArchive(CancellationToken cancellationToken, params string[] fileNames)
    {
        try
        {
            var id = await _archiveService.CreateArchiveTaskAsync(fileNames, cancellationToken);

            return Ok(id);
        }
        catch (FileNotFoundException exception)
        {
            return BadRequest($"{exception.Message}: {exception.FileName}");
        }
    }

    [HttpGet("status/{id}")]
    public async Task<IActionResult> CheckStatus(Guid id)
    {
        try
        {
            var archiveTask = await _archiveService.GetTaskStatusAsync(id);

            return Ok(archiveTask.Status.ToString());
        }
        catch (KeyNotFoundException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("download/{id}")]
    public async Task<IActionResult> DownloadArchive(Guid id)
    {
        try
        {
            var archiveTask = await _archiveService.GetTaskStatusAsync(id);

            if (archiveTask.Status != ArchiveTaskStatus.Completed)
            {
                return BadRequest($"Файл еще не готов к скачиванию. Статус: {archiveTask.Status.ToString()}");
            }

            var fileStream = await _archiveService.DownloadArchiveAsync(id);

            return File(fileStream, "application/zip", $"archive-{id}");
        }
        catch (KeyNotFoundException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}