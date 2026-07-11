using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.ActiveSessions;

public sealed class ActiveSessionRepository : IActiveSessionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ActiveSessionRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ActiveSession>> GetActiveSessionsAsync()
    {
        const string sql = @"
SELECT
    s.session_id AS SessionId,
    s.login_name AS LoginName,
    s.host_name AS HostName,
    s.program_name AS ProgramName,
    s.status AS Status,
    r.command AS Command,
    DB_NAME(r.database_id) AS DatabaseName,
    r.cpu_time AS CpuTime,
    r.reads AS Reads,
    r.writes AS Writes,
    s.login_time AS LoginTime
FROM sys.dm_exec_sessions s
LEFT JOIN sys.dm_exec_requests r
    ON s.session_id = r.session_id
WHERE s.is_user_process = 1
ORDER BY s.session_id;";

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<ActiveSession>(sql);
    }
}