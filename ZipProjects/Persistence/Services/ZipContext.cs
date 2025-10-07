using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Services;

public class ZipContext : DbContext
{
    public DbSet<LogEntry> Logs { get; set; } = null!;

    public ZipContext(DbContextOptions<ZipContext> options) : base(options)
    {
        Database.EnsureCreated();
    }
}