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
    [Description("Returns an overall health assessment of the SQL Server instance.")]
    public async Task<object> CheckHealthAsync()
    {
        var health = await _healthService.GetServerHealthAsync();

        return new
        {
            health.ServerName,
            health.Score,
            OverallStatus = health.OverallStatus.ToString(),
            health.Checks,
            health.Recommendations,
            health.CheckedAt
        };
    }
}