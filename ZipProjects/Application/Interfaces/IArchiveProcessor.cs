using Domain.Entities;

namespace Application.Interfaces;

public interface IArchiveProcessor
{
    Task<string> CreateArchiveAsync(ArchiveTask task, CancellationToken cancellationToken = default);
}