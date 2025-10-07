using Application.Interfaces;
using ArchiveProcessing.Services;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ArchiveProcessing;

public static class Bootstrapper
{
    public static IServiceCollection AddArchiveProcessingLayer(this IServiceCollection services)
    {
        services.AddMemoryCache();
        
        services.AddScoped<ZipArchiveProcessor>();
        
        services.AddScoped<IArchiveProcessor>(serviceProvider =>
        {
            var baseProcessor = serviceProvider.GetRequiredService<ZipArchiveProcessor>();
            var memoryCache = serviceProvider.GetRequiredService<IMemoryCache>();
            
            return new CachedZipArchiveProcessor(baseProcessor, memoryCache);
        });

        return services;
    }
}