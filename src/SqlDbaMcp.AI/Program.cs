
using SqlDbaMcp.AI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SqlDbaMcp.AI.Options;

var builder = Host.CreateApplicationBuilder(args);
builder.Environment.ContentRootPath = AppContext.BaseDirectory;

builder.Configuration
    .AddJsonFile(
    Path.Combine(builder.Environment.ContentRootPath, "appsettings.json"),
    optional: false)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables();

builder.Services.Configure<AIOptions>(
    builder.Configuration.GetSection(AIOptions.SectionName));

    builder.Services.AddHttpClient();

builder.Services.AddSingleton<IAIChatService, AIChatService>();

var aiOptions = builder.Configuration
    .GetSection(AIOptions.SectionName)
    .Get<AIOptions>()
    ?? throw new InvalidOperationException("AI configuration is missing.");


builder.Services.AddSingleton<IAIChatService, AIChatService>();

var host = builder.Build();

var ai = host.Services.GetRequiredService<IAIChatService>();

var response = await ai.AskAsync(
    "Reply with exactly: Hello from GitHub Models!");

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

