using Domain.Enums;

namespace Domain.Entities;

public class ArchiveTask
{
    public Guid Id { get; init; }
    public string[] FileNames { get; init; }
    public ArchiveTaskStatus Status { get; private set; }
    public string? ArchivePath { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    private ArchiveTask() { }
    
    public ArchiveTask(Guid id, string[] fileNames)
    {
        Id = id;
        FileNames = fileNames ?? throw new ArgumentNullException(nameof(fileNames));
        Status = ArchiveTaskStatus.Pending;
    }

    public void Start()
    {
        Status = ArchiveTaskStatus.InProgress;
    }

    public void Complete(string archivePath)
    {
        ArchivePath = archivePath ?? throw new ArgumentNullException(nameof(archivePath));
        Status = ArchiveTaskStatus.Completed;
    }

    public void Fail(string errorMessage)
    {
        ErrorMessage = errorMessage;
        Status = ArchiveTaskStatus.Failed;
    }
}