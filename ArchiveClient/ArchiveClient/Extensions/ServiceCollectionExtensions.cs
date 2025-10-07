using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddArchiveService(this IServiceCollection services, string baseUrl)
    {
        services.AddHttpClient<ArchiveService>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
        });

        services.AddSingleton<ArchiveService>();
        
        return services;
    }
}