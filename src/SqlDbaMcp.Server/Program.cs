using SqlDbaMcp.Server.Tools;
using ModelContextProtocol.AspNetCore;
using Serilog;
using SqlDbaMcp.Server.Middleware;
using SqlDbaMcp.Application.DatabaseInformation;
using SqlDbaMcp.Application.DependencyInjection;
using SqlDbaMcp.Application.ServerInformation;
using SqlDbaMcp.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<ServerInformationTool>()
    .WithTools<DatabaseInformationTool>();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/sql-dba-mcp-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Register Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<GlobalExceptionMiddleware>();

// Health Check
app.MapGet("/", () => "SQL DBA MCP Server is running.");

// Server Information Endpoint
app.MapGet(
    "/api/server-information",
    async (IServerInformationService service) =>
    {
        return Results.Ok(await service.GetServerInformationAsync());
    });

// Database Inventory Endpoint
app.MapGet(
    "/api/databases",
    async (IDatabaseInformationService service) =>
    {
        return Results.Ok(await service.GetDatabasesAsync());
    });

    app.MapMcp("/mcp");

app.Run();