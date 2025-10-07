using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class LogEntry
{
    [Key]
    public int Id { get; set; }
        
    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
    [Required]
    [MaxLength(10)]
    public string Level { get; set; } = string.Empty;
        
    [Required]
    public string Message { get; set; } = string.Empty;
        
    public string? Exception { get; set; }
        
    [MaxLength(100)]
    public string? Source { get; set; }
        
    public Guid? TaskId { get; set; }

    public LogEntry(string level, string message, string? exception = null, 
        string? source = null, Guid? taskId = null)
    {
        Level = level;
        Message = message;
        Exception = exception;
        Source = source;
        TaskId = taskId;
        Timestamp = DateTime.UtcNow;
    }

    protected LogEntry() { }
}
