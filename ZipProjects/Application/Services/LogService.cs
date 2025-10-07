using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class LogService : ILogService
{
    private readonly ILogEntryRepository _logRepository;
    private readonly ILogger<LogService> _logger;

    public LogService(ILogEntryRepository logRepository, ILogger<LogService> logger)
    {
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task InfoAsync(string message, string? source = null, Guid? taskId = null)
    {
        await _logRepository.AddLogAsync("INFO", message, null, source, taskId);
        _logger.LogInformation("LOG: {Message} [Source: {Source}, Task: {TaskId}]", 
            message, source, taskId);
    }

    public async Task ErrorAsync(string message, Exception? ex = null, string? source = null, Guid? taskId = null)
    {
        await _logRepository.AddLogAsync("ERROR", message, ex?.ToString(), source, taskId);
        _logger.LogError(ex, "LOG ERROR: {Message} [Source: {Source}, Task: {TaskId}]", 
            message, source, taskId);
    }

    public async Task WarningAsync(string message, string? source = null, Guid? taskId = null)
    {
        await _logRepository.AddLogAsync("WARNING", message, null, source, taskId);
        _logger.LogWarning("LOG WARNING: {Message} [Source: {Source}, Task: {TaskId}]", 
            message, source, taskId);
    }

    public async Task DebugAsync(string message, string? source = null, Guid? taskId = null)
    {
        await _logRepository.AddLogAsync("DEBUG", message, null, source, taskId);
        _logger.LogDebug("LOG DEBUG: {Message} [Source: {Source}, Task: {TaskId}]", 
            message, source, taskId);
    }
}