using Application.Interfaces;
using Common.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public static class Bootstrapper
{
    public static IServiceCollection AddCommonLayer(this IServiceCollection services)
    {
        services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
        services.AddHostedService<ArchiveBackgroundService>();
        
        return services;
    }
}