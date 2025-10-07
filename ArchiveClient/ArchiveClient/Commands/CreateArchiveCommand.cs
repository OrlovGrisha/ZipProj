using System.CommandLine;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Commands;

public class CreateArchiveCommand : BaseCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
        var command = new Command("create-archive", "Create archive from files");
        
        var filesArgument = new Argument<string[]>("files", "Files to include in archive");
        command.AddArgument(filesArgument);
        
        command.SetHandler(async (string[] files) =>
        {
            try
            {
                var archiveService = serviceProvider.GetRequiredService<ArchiveService>();
                var archiveId = await archiveService.CreateArchiveAsync(files);
                
                DisplaySuccess($"Create archive task is started, id: {archiveId}");
            }
            catch (Exception ex)
            {
                DisplayError(ex.Message);
            }
            
        }, filesArgument);

        return command;
    }
}