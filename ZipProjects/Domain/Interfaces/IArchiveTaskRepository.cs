using Domain.Entities;

namespace Domain.Interfaces;

public interface IArchiveTaskRepository
{
    Task<ArchiveTask> CreateAsync(ArchiveTask archive, CancellationToken cancellationToken = default);
    Task<ArchiveTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(ArchiveTask task, CancellationToken cancellationToken = default);
}