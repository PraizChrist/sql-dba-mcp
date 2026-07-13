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
    @@SERVERNAME AS Name,
    CASE
        WHEN DATABASEPROPERTYEX(DB_NAME(), 'Status') = 'ONLINE'
            THEN 'Healthy'
        ELSE 'Unhealthy'
    END AS Summary;";

        using var connection = _connectionFactory.CreateConnection();

        var result = await connection.QuerySingleAsync(sql);

        return new HealthCheckResult
        {
            Name = result.Name,
            Status = HealthStatus.Healthy,
            Summary = result.Summary,
            CheckedAt = DateTime.UtcNow
        };
    }
}