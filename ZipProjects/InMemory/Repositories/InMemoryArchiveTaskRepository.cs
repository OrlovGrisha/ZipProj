using System.Collections.Concurrent;
using Domain.Entities;
using Domain.Interfaces;

namespace InMemory.Repositories;

public class InMemoryArchiveTaskRepository : IArchiveTaskRepository
{
    private readonly ConcurrentDictionary<Guid, ArchiveTask> _tasks = new();
    
    public Task<ArchiveTask> CreateAsync(ArchiveTask task, CancellationToken cancellationToken = default)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        if (_tasks.ContainsKey(task.Id))
        {
            throw new InvalidOperationException($"Task with ID '{task.Id}' already exists");
        }

        if (!_tasks.TryAdd(task.Id, task))
        {
            throw new InvalidOperationException($"Failed to store task with ID '{task.Id}'");
        }
        
        return Task.FromResult(task);
    }

    public Task<ArchiveTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _tasks.TryGetValue(id, out var task);
        
        return Task.FromResult(task);
    }

    public Task UpdateAsync(ArchiveTask task, CancellationToken cancellationToken = default)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        if (!_tasks.ContainsKey(task.Id))
        {
            throw new KeyNotFoundException($"Task with ID '{task.Id}' not found");
        }

        _tasks[task.Id] = task;

        return Task.CompletedTask;
    }
}