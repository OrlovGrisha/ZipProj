using Domain.Entities;

namespace Domain.Interfaces;

public interface IFileRepository
{
    Task<IEnumerable<StoredFile>> GetFilesAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default);
    Task<StoredFile?> GetByNameAsync(string fileName, CancellationToken cancellationToken = default);
}