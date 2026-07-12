using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.WaitStatistics;

public sealed class WaitStatisticRepository
    : IWaitStatisticRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public WaitStatisticRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WaitStatistic>> GetWaitStatisticsAsync()
    {
        const string sql = @"
SELECT TOP (25)
    wait_type AS WaitType,
    wait_time_ms AS WaitTimeMs,
    waiting_tasks_count AS WaitingTasksCount,
    signal_wait_time_ms AS SignalWaitTimeMs
FROM sys.dm_os_wait_stats
WHERE wait_type NOT LIKE 'SLEEP%'
  AND waiting_tasks_count > 0
ORDER BY wait_time_ms DESC;";

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<WaitStatistic>(sql);
    }
}