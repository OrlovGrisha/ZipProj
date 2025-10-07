using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Application.Tests.Services;

public class ArchiveServiceTests
{
    private readonly Mock<IFileRepository> _mockFileRepository;
    private readonly Mock<IArchiveTaskRepository> _mockTaskRepository;
    private readonly Mock<IArchiveProcessor> _mockArchiveProcessor;
    private readonly Mock<IBackgroundTaskQueue> _mockTaskQueue;
    private readonly Mock<ILogService> _mockLogService;
    private readonly ArchiveService _archiveService;

    public ArchiveServiceTests()
    {
        _mockFileRepository = new Mock<IFileRepository>();
        _mockTaskRepository = new Mock<IArchiveTaskRepository>();
        _mockArchiveProcessor = new Mock<IArchiveProcessor>();
        _mockTaskQueue = new Mock<IBackgroundTaskQueue>();
        _mockLogService = new Mock<ILogService>();

        _archiveService = new ArchiveService(
            _mockFileRepository.Object,
            _mockTaskRepository.Object,
            _mockArchiveProcessor.Object,
            _mockTaskQueue.Object,
            _mockLogService.Object);
    }

    [Fact]
    public async Task GetFilesListAsync_ShouldReturnFiles_WhenSuccess()
    {
        // Arrange
        var expectedFiles = new List<StoredFile>
        {
            new StoredFile("file1.txt", "/path/to/file1.txt", 1024),
            new StoredFile("file2.pdf", "/path/to/file2.pdf", 2048)
        };

        _mockFileRepository.Setup(r => r.GetFilesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedFiles);

        // Act
        var result = await _archiveService.GetFilesListAsync(CancellationToken.None);

        // Assert
        Assert.Equal(expectedFiles, result);
        _mockLogService.Verify(l => l.InfoAsync("Запрос на получение всех файлов", null, null), Times.Once);
    }
    

    [Fact]
    public async Task CreateArchiveTaskAsync_ShouldThrow_WhenFileNotFound()
    {
        // Arrange
        var fileNames = new[] { "nonexistent.txt" };
        
        _mockFileRepository.Setup(r => r.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            _archiveService.CreateArchiveTaskAsync(fileNames, CancellationToken.None));

        _mockLogService.Verify(l => l.WarningAsync("Файл nonexistent.txt не был найден", "ValidateFilesExistAsync", null), Times.Once);
    }

    [Fact]
    public async Task GetTaskStatusAsync_ShouldReturnTask_WhenExists()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var expectedTask = new ArchiveTask(taskId, new[] { "file1.txt" });

        _mockTaskRepository.Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTask);

        // Act
        var result = await _archiveService.GetTaskStatusAsync(taskId, CancellationToken.None);

        // Assert
        Assert.Equal(expectedTask, result);
        _mockLogService.Verify(l => l.InfoAsync("Проверка статуса задачи", "GetTaskStatusAsync", taskId), Times.Once);
    }

    [Fact]
    public async Task GetTaskStatusAsync_ShouldThrow_WhenTaskNotFound()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        
        _mockTaskRepository.Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ArchiveTask?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _archiveService.GetTaskStatusAsync(taskId, CancellationToken.None));

        _mockLogService.Verify(l => l.WarningAsync("Задача с таким номером не была найдена", "GetTaskStatusAsync", taskId), Times.Once);
    }
}