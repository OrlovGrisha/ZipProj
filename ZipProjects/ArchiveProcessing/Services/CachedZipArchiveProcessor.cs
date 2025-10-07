using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace ArchiveProcessing.Services;

public class CachedZipArchiveProcessor : IArchiveProcessor
{
    private readonly IArchiveProcessor _innerProcessor;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(1);

    public CachedZipArchiveProcessor(
        IArchiveProcessor innerProcessor, 
        IMemoryCache cache)
    {
        _innerProcessor = innerProcessor;
        _cache = cache;
    }

    public async Task<string> CreateArchiveAsync(ArchiveTask task, CancellationToken cancellationToken)
    {
        var cacheKey = string.Join("+", task.FileNames.OrderBy(f => f));
        
        if (_cache.TryGetValue(cacheKey, out string archivePath))
        {
            if (File.Exists(archivePath))
            {
                return archivePath;
            }
        }
        
        archivePath = await _innerProcessor.CreateArchiveAsync(task, cancellationToken);
        
        _cache.Set(cacheKey, archivePath, _cacheDuration);
            
        return archivePath;
    }
}