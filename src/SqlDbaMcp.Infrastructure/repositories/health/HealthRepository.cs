using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.Health;

public sealed class HealthRepository : IHealthRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public HealthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<HealthCheckResult> GetServerHealthAsync()
    {
        const string sql = @"
SELECT
    @@SERVERNAME AS ServerName,
    CASE
        WHEN DATABASEPROPERTYEX(DB_NAME(), 'Status') = 'ONLINE'
            THEN 1
        ELSE 0
    END AS IsHealthy;";

        using var connection = _connectionFactory.CreateConnection();

        var result = await connection.QuerySingleAsync(sql);

        var healthResult = new HealthCheckResult
        {
            ServerName = result.ServerName,
            Score = result.IsHealthy == 1 ? 100 : 0,
            OverallStatus = result.IsHealthy == 1
                ? HealthStatus.Healthy
                : HealthStatus.Critical,
            CheckedAt = DateTime.UtcNow
        };

        healthResult.Checks.Add(new HealthCheck
        {
            Name = "SQL Server Availability",
            Status = healthResult.OverallStatus,
            Message = result.IsHealthy == 1
                ? "SQL Server is online."
                : "SQL Server is unavailable."
        });

        if (result.IsHealthy == 1)
        {
            healthResult.Recommendations.Add(
                "Server is healthy.");
        }
        else
        {
            healthResult.Recommendations.Add(
                "Investigate SQL Server availability immediately.");
        }

        return healthResult;
    }
}