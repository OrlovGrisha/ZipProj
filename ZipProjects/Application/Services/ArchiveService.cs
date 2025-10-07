using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ArchiveService : IArchiveService
{
    private readonly IFileRepository _fileRepository;
    private readonly IArchiveTaskRepository _taskRepository;
    private readonly IArchiveProcessor _archiveProcessor; // Сервис для непосредственной архивации
    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly ILogService _logService;

    public ArchiveService(
        IFileRepository fileRepository,
        IArchiveTaskRepository taskRepository,
        IArchiveProcessor archiveProcessor,
        IBackgroundTaskQueue taskQueue,
        ILogService logService)
    {
        _fileRepository = fileRepository;
        _taskRepository = taskRepository;
        _archiveProcessor = archiveProcessor;
        _taskQueue = taskQueue;
        _logService = logService;
    }

    public async Task<IEnumerable<StoredFile>> GetFilesListAsync(CancellationToken cancellationToken)
    {
        await _logService.InfoAsync("Запрос на получение всех файлов");
        
        return await _fileRepository.GetFilesAsync(cancellationToken);
    }

    public async Task<Guid> CreateArchiveTaskAsync(string[] fileNames, CancellationToken cancellationToken)
    {
        await _logService.DebugAsync("Проверка существования введенных пользователем файлов", "CreateArchiveTaskAsync");
        await ValidateFilesExistAsync(fileNames, cancellationToken);
        
        var taskId = Guid.NewGuid();
        var archiveTask = new ArchiveTask(taskId, fileNames);
        await _logService.InfoAsync("Создание новой задачи", "CreateArchiveTaskAsync", taskId);

        await _logService.InfoAsync("Сохранение задачи", "CreateArchiveTaskAsync", taskId);
        await _taskRepository.CreateAsync(archiveTask, cancellationToken);

        await _logService.InfoAsync("Добавление задачи в очередь", "CreateArchiveTaskAsync", taskId);
        _taskQueue.QueueBackgroundWorkItem(ct => ProcessArchiveTask(archiveTask.Id, ct));

        return taskId;
    }

    public async Task<ArchiveTask> GetTaskStatusAsync(Guid taskId, CancellationToken cancellationToken)
    {
        await _logService.InfoAsync("Проверка статуса задачи", "GetTaskStatusAsync", taskId);
        
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);
        
        if (task is null)
        {
            await _logService.WarningAsync("Задача с таким номером не была найдена", "GetTaskStatusAsync", taskId);
            throw new KeyNotFoundException($"Задача с таким номером {taskId} не была найдена");
        }

        return task;
    }

    public async Task<FileStream> DownloadArchiveAsync(Guid taskId, CancellationToken cancellationToken)
    {
        await _logService.InfoAsync("Запрос на скачивания архива");
        
        var task = await GetTaskStatusAsync(taskId, cancellationToken);
        
        if (task.Status != ArchiveTaskStatus.Completed)
        {
            await _logService.WarningAsync($"Архив не готов к скачиванию. Текущий статус: {task.Status.ToString()}");
            
            throw new InvalidOperationException(
                $"Архив не готов к скачиванию. Текущий статус: {task.Status.ToString()}");
        }

        if (string.IsNullOrEmpty(task.ArchivePath))
        {
            await _logService.WarningAsync("Путь к архиву не указан");
            
            throw new InvalidOperationException("Путь к архиву не указан");
        }
        
        return new FileStream(task.ArchivePath!, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    private async Task ValidateFilesExistAsync(string[] fileNames, CancellationToken cancellationToken)
    {
        foreach (var fileName in fileNames)
        {
            var fileExists = await _fileRepository.ExistsAsync(fileName, cancellationToken);
            if (!fileExists)
            {
                await _logService.WarningAsync($"Файл {fileName} не был найден", "ValidateFilesExistAsync");
                throw new FileNotFoundException("Файл не найден", fileName);
            }
        }
    }

    private async Task ProcessArchiveTask(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null) return;

        try
        {
            task.Start();
            await _taskRepository.UpdateAsync(task, cancellationToken);
            
            var archivePath = await _archiveProcessor.CreateArchiveAsync(task, cancellationToken);
            
            task.Complete(archivePath);
            await _taskRepository.UpdateAsync(task, cancellationToken);
        }
        catch (Exception ex)
        {
            task.Fail(ex.Message);
            await _taskRepository.UpdateAsync(task, cancellationToken);
        }
    }
}