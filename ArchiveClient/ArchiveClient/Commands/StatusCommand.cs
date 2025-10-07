using System.CommandLine;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient.Commands;

public class StatusCommand : BaseCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
        var command = new Command("status", "Check archive status");
        var idArgument = new Argument<Guid>("id", "Archive task ID");
        command.AddArgument(idArgument);
        
        command.SetHandler(async (Guid id) =>
        {
            try
            {
                var archiveService = serviceProvider.GetRequiredService<ArchiveService>();
                var status = await archiveService.GetStatusAsync(id);

                switch (status.ToLower())
                {
                    case "pending":
                        Console.WriteLine("Archive in queue, please wait...");
                        break;
                    case "inprogress":
                        Console.WriteLine("Process in progress, please wait...");
                        break;
                    case "completed":
                        DisplaySuccess("Archive has been created.");
                        break;
                    case "failed":
                        DisplayError("Archive creation failed.");
                        break;
                    default:
                        Console.WriteLine($"Status: {status}");
                        break;
                }
            }
            catch (Exception exception)
            {
                DisplayError(exception.Message);
            }
        }, idArgument);

        return command;
    }
}