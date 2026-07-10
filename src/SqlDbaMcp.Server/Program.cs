using Microsoft.Extensions.DependencyInjection;
using SqlDbaMcp.Application.DependencyInjection;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register Infrastructure Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Create a service scope
using (var scope = app.Services.CreateScope())
{
    var repository = scope.ServiceProvider
        .GetRequiredService<IServerInformationRepository>();

    var server = await repository.GetServerInformationAsync();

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
}

// Simple endpoint so the application can start normally
app.MapGet("/", () => "SQL DBA MCP Server is running.");

app.Run();