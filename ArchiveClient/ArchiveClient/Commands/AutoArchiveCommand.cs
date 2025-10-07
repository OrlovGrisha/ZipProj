using System.CommandLine;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Commands;

public class AutoArchiveCommand : BaseCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
        var command = new Command("auto-archive", "Create, wait and download archive automatically");
        
        var filesArgument = new Argument<string[]>("files", "Files to include in archive");
        var delayOption = new Option<int>(new[] { "--delay", "-d" }, () => 2000, "Delay between status checks in milliseconds");
        
        command.AddArgument(filesArgument);
        command.AddOption(delayOption);
        
        command.SetHandler(async (string[] files, int delay) =>
        {
            try
            {
                var archiveService = serviceProvider.GetRequiredService<ArchiveService>();
                await CreateWaitAndDownloadAsync(archiveService, files, delay);
            }
            catch (Exception ex)
            {
                DisplayError($"Error: {ex.Message}");
            }
        }, filesArgument, delayOption);

        return command;
    }
    
    private static async Task CreateWaitAndDownloadAsync(ArchiveService archiveService, string[] files, int delayMs)
    {
        var archiveId = await archiveService.CreateArchiveAsync(files);
        archiveId = archiveId.Trim('"');
        
        Console.WriteLine("Waiting for archive to be ready...");
        
        string status;
        do
        {
            await Task.Delay(delayMs);
            status = await archiveService.GetStatusAsync(Guid.Parse(archiveId));
            Console.WriteLine($"Current status {archiveId}: {status}");
            
        } while (status.ToLower() == "pending" || status.ToLower() == "inprogress");
        
        if (status.ToLower() == "completed")
        {
            Console.WriteLine($"Downloading archive {archiveId}");
            await archiveService.DownloadArchiveAsync(Guid.Parse(archiveId));
            Console.WriteLine($"Archive {archiveId} downloaded successfully to directory Archives!");
        }
        else
        {
            Console.WriteLine($"Archive failed with status: {status}");
        }
    }
}