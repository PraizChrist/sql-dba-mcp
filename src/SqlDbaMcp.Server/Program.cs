using Microsoft.Extensions.DependencyInjection;
using SqlDbaMcp.Application.DependencyInjection;
using SqlDbaMcp.Application.DatabaseInformation;
using SqlDbaMcp.Application.ServerInformation;
using SqlDbaMcp.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Create a service scope
using (var scope = app.Services.CreateScope())
{
    // Server Information
    var serverService = scope.ServiceProvider
        .GetRequiredService<IServerInformationService>();

    var server = await serverService.GetServerInformationAsync();

    Console.WriteLine();
    Console.WriteLine("========== SQL Server Information ==========");
    Console.WriteLine($"Server Name      : {server.ServerName}");
    Console.WriteLine($"Machine Name     : {server.MachineName}");
    Console.WriteLine($"Instance Name    : {server.InstanceName}");
    Console.WriteLine($"Edition          : {server.Edition}");
    Console.WriteLine($"Product Version  : {server.ProductVersion}");
    Console.WriteLine($"Product Level    : {server.ProductLevel}");
    Console.WriteLine($"Engine Edition   : {server.EngineEdition}");
    Console.WriteLine($"Clustered        : {server.IsClustered}");
    Console.WriteLine($"Process ID       : {server.ProcessId}");
    Console.WriteLine($"Started          : {server.SqlServerStartTime}");
    Console.WriteLine("============================================");

    // Database Inventory
    var databaseService = scope.ServiceProvider
        .GetRequiredService<IDatabaseInformationService>();

    var databases = await databaseService.GetDatabasesAsync();

    Console.WriteLine();
    Console.WriteLine("============== Database Inventory ==============");
    Console.WriteLine(
        $"{ "Database",-25}" +
        $"{ "State",-12}" +
        $"{ "Recovery",-12}" +
        $"{ "Compat",-10}" +
        $"{ "Size (MB)",12}");
    Console.WriteLine(new string('-', 75));

    foreach (var database in databases)
    {
        Console.WriteLine(
            $"{database.Name,-25}" +
            $"{database.State,-12}" +
            $"{database.RecoveryModel,-12}" +
            $"{database.CompatibilityLevel,-10}" +
            $"{database.SizeMB,12:N2}");
    }

    Console.WriteLine("================================================");
}

// Simple endpoint so the application can start normally
app.MapGet("/", () => "SQL DBA MCP Server is running.");

app.Run();