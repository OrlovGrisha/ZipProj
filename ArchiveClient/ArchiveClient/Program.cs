using System.CommandLine;
using ArchiveClient.Commands;
using ArchiveClient.Extensions;
using ArchiveClient.Models;
using ArchiveClient.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiveClient;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddArchiveService("http://localhost:5216");

        var serviceProvider = services.BuildServiceProvider();

        var rootCommand = new RootCommand();
        
        rootCommand.AddCommand(ListCommand.Create(serviceProvider));
        rootCommand.AddCommand(CreateArchiveCommand.Create(serviceProvider));
        rootCommand.AddCommand(StatusCommand.Create(serviceProvider));
        rootCommand.AddCommand(DownloadCommand.Create(serviceProvider));
        rootCommand.AddCommand(AutoArchiveCommand.Create(serviceProvider));
        
        if (args.Length == 0)
        {
            RunInteractiveMode(rootCommand);
        }
        else
        {
            await rootCommand.InvokeAsync(args);
        }
    }
    
    private static void RunInteractiveMode(RootCommand rootCommand)
    {
        Console.WriteLine("Client was started.");
        Console.WriteLine("Press <Enter> to exit...");
        Console.WriteLine("-h to see commands");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
                break;

            var inputArgs = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            rootCommand.InvokeAsync(inputArgs).GetAwaiter().GetResult();
        }
    }
}
