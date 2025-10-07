using Domain.Entities;

namespace Domain.Interfaces;

public interface ILogEntryRepository
{
    Task AddLogAsync(LogEntry logEntry);
    Task AddLogAsync(string level, string message, string? exception = null, 
        string? source = null, Guid? taskId = null);
}