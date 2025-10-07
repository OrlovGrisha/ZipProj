using System.CommandLine;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Commands;

public class ListCommand : BaseCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
        var command = new Command("list", "Get a list of available files.");
        
        Func<Task> handler = async () =>
        {
            try
            {
                var archiveService = serviceProvider.GetRequiredService<ArchiveService>();
                
                var files = await archiveService.GetFilesAsync();
                DisplaySuccess(string.Join(" ", files));
            }
            catch (Exception ex)
            {
                DisplayError(ex.Message);
            }
        };

        command.SetHandler(handler);

        return command;
    }
}