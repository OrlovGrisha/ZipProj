using Application;
using ArchiveProcessing;
using Common;
using InMemory;
using Persistence;
using Scalar.AspNetCore;

class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
        builder.Services.AddControllers();

        builder.Services.AddInMemoryLayer();
        builder.Services.AddCommonLayer();
        builder.Services.AddArchiveProcessingLayer();
        builder.Services.AddApplicationLayer();
        builder.Services.AddPersistenceLayer(builder.Configuration.GetConnectionString("DefaultConnection")!);
        
        var app = builder.Build();
        
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapControllers();
        
        app.Run();
    }
}