var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");

if (File.Exists(envPath))
{
    DotNetEnv.Env.NoClobber().Load(envPath);
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Arynvox")
    ?? throw new InvalidOperationException("Не задана строка подключения Arynvox db");

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();


