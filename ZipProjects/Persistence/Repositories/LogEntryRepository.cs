using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence.Services;

namespace Persistence.Repositories;

public class LogEntryRepository : ILogEntryRepository
{
        private readonly ZipContext _context;
        private readonly ILogger<LogEntryRepository> _logger;

        public LogEntryRepository(ZipContext context, ILogger<LogEntryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task AddLogAsync(LogEntry logEntry)
        {
            try
            {
                _context.Logs.Add(logEntry);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save log to database");
            }
        }

        public async Task AddLogAsync(string level, string message, string? exception = null, 
                                    string? source = null, Guid? taskId = null)
        {
            var logEntry = new LogEntry(level, message, exception, source, taskId);
            await AddLogAsync(logEntry);
        }

}