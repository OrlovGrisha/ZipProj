using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class Bootstrapper
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IArchiveService, ArchiveService>();

        services.AddScoped<ILogService, LogService>();
        
        return services;
    }
}