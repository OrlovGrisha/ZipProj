namespace Application.Interfaces;

public interface ILogService
{
    public Task InfoAsync(string message, string? source = null, Guid? taskId = null);

    public Task ErrorAsync(string message, Exception? ex = null, string? source = null, Guid? taskId = null);

    public Task WarningAsync(string message, string? source = null, Guid? taskId = null);
    public Task DebugAsync(string message, string? source = null, Guid? taskId = null);
}