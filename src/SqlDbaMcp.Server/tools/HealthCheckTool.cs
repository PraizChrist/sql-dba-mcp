using ModelContextProtocol.Server;
using SqlDbaMcp.Application.Health;
using System.ComponentModel;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class HealthCheckTool
{
    private readonly IHealthService _healthService;

    public HealthCheckTool(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [McpServerTool]
    [Description("Checks the overall health of the SQL Server instance.")]
    public async Task<object> CheckHealthAsync()
    {
        var health = await _healthService.GetServerHealthAsync();

        return new
        {
            health.Name,
            Status = health.Status.ToString(),
            health.Summary,
            health.Findings,
            health.CheckedAt
        };
    }
}