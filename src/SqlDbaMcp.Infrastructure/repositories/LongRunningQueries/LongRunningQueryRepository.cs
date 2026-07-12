using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.LongRunningQueries;

public sealed class LongRunningQueryRepository
    : ILongRunningQueryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public LongRunningQueryRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<LongRunningQuery>> GetLongRunningQueriesAsync()
    {
        const string sql = @"
SELECT TOP (20)
    r.session_id AS SessionId,
    s.login_name AS LoginName,
    s.host_name AS HostName,
    DB_NAME(r.database_id) AS DatabaseName,
    s.status AS Status,
    r.command AS Command,
    r.cpu_time AS CpuTimeMs,
    r.total_elapsed_time AS TotalElapsedTimeMs,
    r.reads AS Reads,
    r.writes AS Writes,
    st.text AS SqlText
FROM sys.dm_exec_requests r
INNER JOIN sys.dm_exec_sessions s
    ON r.session_id = s.session_id
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) st
WHERE s.is_user_process = 1
ORDER BY r.total_elapsed_time DESC;";
        
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<LongRunningQuery>(sql);
    }
}