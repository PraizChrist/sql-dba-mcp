using SqlDbaMcp.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SqlDbaMcp.AI.Options;
using SqlDbaMcp.AI.Orchestration;
using SqlDbaMcp.AI.Services;
using SqlDbaMcp.Application.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Environment.ContentRootPath = AppContext.BaseDirectory;

// Configuration
builder.Configuration
    .AddJsonFile(
        Path.Combine(builder.Environment.ContentRootPath, "appsettings.json"),
        optional: false)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables();

// Options
builder.Services.Configure<AIOptions>(
    builder.Configuration.GetSection(AIOptions.SectionName));

builder.Services.AddHttpClient();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<IAIChatService, AIChatService>();
builder.Services.AddSingleton<IAIOrchestrator, AIOrchestrator>();

var host = builder.Build();

// Resolve orchestrator
var orchestrator = host.Services.GetRequiredService<IAIOrchestrator>();

// Test prompt
var response = await orchestrator.ProcessAsync(
    "How healthy is my SQL Server?");

Console.WriteLine();
Console.WriteLine("AI Response");
Console.WriteLine("--------------------------------");
Console.WriteLine(response);
Console.WriteLine();

Console.WriteLine("==================================");
Console.WriteLine(" SQL DBA MCP AI Assistant");
Console.WriteLine("==================================");
Console.WriteLine();
Console.WriteLine("AI Host started successfully.");

await host.RunAsync();