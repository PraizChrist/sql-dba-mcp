using SqlDbaMcp.Application.Backups;
using SqlDbaMcp.Application.LongRunningQueries;
using SqlDbaMcp.Application.WaitStatistics;
using SqlDbaMcp.Application.BlockingSessions;
using SqlDbaMcp.Application.ActiveSessions;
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
    .WithTools<DatabaseInformationTool>()
    .WithTools<ActiveSessionTool>()
    .WithTools<BlockingSessionTool>()
    .WithTools<WaitStatisticTool>()
    .WithTools<LongRunningQueryTool>()
    .WithTools<BackupHistoryTool>()
    .WithTools<HealthCheckTool>();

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

    // Active Sessions Endpoint
app.MapGet(
    "/api/active-sessions",
    async (IActiveSessionService service) =>
    {
        return Results.Ok(await service.GetActiveSessionsAsync());
    });

    // Blocking Sessions Endpoint
app.MapGet(
    "/api/blocking-sessions",
    async (IBlockingSessionService service) =>
    {
        return Results.Ok(await service.GetBlockingSessionsAsync());
    });

    app.MapMcp("/mcp");

    app.MapGet(
    "/api/wait-statistics",
    async (IWaitStatisticService service) =>
    {
        return Results.Ok(await service.GetWaitStatisticsAsync());
    });

    app.MapGet(
    "/api/long-running-queries",
    async (ILongRunningQueryService service) =>
    {
        return Results.Ok(await service.GetLongRunningQueriesAsync());
    });


    app.MapGet(
    "/api/backup-history",
    async (IBackupHistoryService service) =>
    {
        return Results.Ok(await service.GetBackupHistoryAsync());
    });

app.Run();