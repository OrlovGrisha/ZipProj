using Domain.Interfaces;
using InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace InMemory;

public static class Bootstrapper
{
    public static IServiceCollection AddInMemoryLayer(this IServiceCollection services)
    {
        services.AddSingleton<IArchiveTaskRepository, InMemoryArchiveTaskRepository>();
        services.AddSingleton<IFileRepository, InMemoryFileRepository>();
        
        return services;
    }
}