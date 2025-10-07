using System.CommandLine;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Commands;

public class DownloadCommand : BaseCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
        var command = new Command("download", "Download archive");
        var archiveId = new Argument<Guid>("id", "Archive task ID");
        
        command.AddArgument(archiveId);
        
        command.SetHandler(async (Guid id) =>
        {
            try
            {
                var archiveService = serviceProvider.GetRequiredService<ArchiveService>();
                await archiveService.DownloadArchiveAsync(id);
                DisplaySuccess($"Archive downloaded to directory Archives");
            }
            catch (Exception ex)
            {
                DisplayError(ex.Message);
            }
        }, archiveId);

        return command;
    }
}