using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;
using Persistence.Services;

namespace Persistence;

public static class Bootstrapper
{
    public static IServiceCollection AddPersistenceLayer(this IServiceCollection services, string connectionStrings)
    {
        services.AddDbContext<ZipContext>(options => options.UseNpgsql(connectionStrings));

        services.AddScoped<ILogEntryRepository, LogEntryRepository>();
        
        return services;
    }
}