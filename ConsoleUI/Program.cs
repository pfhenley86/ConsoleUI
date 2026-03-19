using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace ConsoleUI;

// DI, Serilog, Settings
class Program
{
    static void Main(string[] args)
    {
        var buiilder = new ConfigurationBuilder();
        BuildConfig(buiilder);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(buiilder.Build())
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();
        
        Log.Logger.Information("Application starting");

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddTransient<IGreetingService, GreetingService>();
            })
            .UseSerilog()
            .Build();
        
        var svc = ActivatorUtilities.CreateInstance<IGreetingService>(host.Services);
        svc.Run();
    }

    static void BuildConfig(IConfigurationBuilder builder)
    {
        builder.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsetings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
            .AddEnvironmentVariables();
    }
}