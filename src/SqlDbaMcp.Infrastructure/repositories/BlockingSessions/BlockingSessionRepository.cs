using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.BlockingSessions;

public sealed class BlockingSessionRepository
    : IBlockingSessionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public BlockingSessionRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<BlockingSession>>
        GetBlockingSessionsAsync()
    {
        const string sql = @"
SELECT
    r.session_id AS SessionId,
    r.blocking_session_id AS BlockingSessionId,
    s.login_name AS LoginName,
    s.host_name AS HostName,
    s.program_name AS ProgramName,
    DB_NAME(r.database_id) AS DatabaseName,
    s.status AS Status,
    r.command AS Command,
    r.wait_time AS WaitTimeMs
FROM sys.dm_exec_requests r
INNER JOIN sys.dm_exec_sessions s
    ON r.session_id = s.session_id
WHERE r.blocking_session_id <> 0
ORDER BY r.blocking_session_id;";

        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QueryAsync<BlockingSession>(sql);
    }
}