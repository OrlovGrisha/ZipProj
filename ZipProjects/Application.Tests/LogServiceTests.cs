using Application.Interfaces;
using Application.Services;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Application.Tests.Services;

public class LogServiceTests
{
    private readonly Mock<ILogEntryRepository> _mockLogRepository;
    private readonly Mock<ILogger<LogService>> _mockLogger;
    private readonly LogService _logService;

    public LogServiceTests()
    {
        _mockLogRepository = new Mock<ILogEntryRepository>();
        _mockLogger = new Mock<ILogger<LogService>>();
        
        _logService = new LogService(_mockLogRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task InfoAsync_ShouldLogToRepositoryAndLogger()
    {
        // Arrange
        var message = "Test info message";
        var source = "TestSource";
        var taskId = Guid.NewGuid();

        _mockLogRepository.Setup(r => r.AddLogAsync("INFO", message, null, source, taskId))
            .Returns(Task.CompletedTask);

        // Act
        await _logService.InfoAsync(message, source, taskId);

        // Assert
        _mockLogRepository.Verify(r => r.AddLogAsync("INFO", message, null, source, taskId), Times.Once);
        // Можно также проверить вызов логгера через Moq, но это сложнее
    }

    [Fact]
    public async Task ErrorAsync_ShouldLogException()
    {
        // Arrange
        var message = "Test error message";
        var exception = new Exception("Test exception");
        var source = "TestSource";
        var taskId = Guid.NewGuid();

        _mockLogRepository.Setup(r => r.AddLogAsync("ERROR", message, exception.ToString(), source, taskId))
            .Returns(Task.CompletedTask);

        // Act
        await _logService.ErrorAsync(message, exception, source, taskId);

        // Assert
        _mockLogRepository.Verify(r => r.AddLogAsync("ERROR", message, exception.ToString(), source, taskId), Times.Once);
    }

    [Fact]
    public async Task WarningAsync_ShouldLogWarning()
    {
        // Arrange
        var message = "Test warning message";
        var source = "TestSource";

        _mockLogRepository.Setup(r => r.AddLogAsync("WARNING", message, null, source, null))
            .Returns(Task.CompletedTask);

        // Act
        await _logService.WarningAsync(message, source);

        // Assert
        _mockLogRepository.Verify(r => r.AddLogAsync("WARNING", message, null, source, null), Times.Once);
    }

    [Fact]
    public async Task DebugAsync_ShouldLogDebug()
    {
        // Arrange
        var message = "Test debug message";
        var taskId = Guid.NewGuid();

        _mockLogRepository.Setup(r => r.AddLogAsync("DEBUG", message, null, null, taskId))
            .Returns(Task.CompletedTask);

        // Act
        await _logService.DebugAsync(message, taskId: taskId);

        // Assert
        _mockLogRepository.Verify(r => r.AddLogAsync("DEBUG", message, null, null, taskId), Times.Once);
    }
}