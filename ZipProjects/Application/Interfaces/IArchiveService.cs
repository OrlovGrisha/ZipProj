using Domain.Entities;

namespace Application.Interfaces;

public interface IArchiveService
{
    Task<IEnumerable<StoredFile>> GetFilesListAsync(CancellationToken cancellationToken = default);
    Task<Guid> CreateArchiveTaskAsync(string[] fileNames, CancellationToken cancellationToken = default);
    Task<ArchiveTask> GetTaskStatusAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<FileStream> DownloadArchiveAsync(Guid taskId, CancellationToken cancellationToken = default);
}