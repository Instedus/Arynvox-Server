using Arynvox.src.Arynvox.Infrastructure.Persistence;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

namespace Arynvox_Server;

public static class Program
{
    public static void Main(string[] args)
    {
        var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");

        if (File.Exists(envPath))
        {
            Env.NoClobber().Load(envPath);
        }

        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Arynvox")
            ?? throw new InvalidOperationException("Arynvox str line db is not set in env file");

        builder.Services.AddDbContext<AppDbContext>(_ =>
        {
            _.UseNpgsql(connectionString);
        });

        var app = builder.Build();

        app.MapGet("/", () => "Hello World!");

        app.Run();
    }
}
