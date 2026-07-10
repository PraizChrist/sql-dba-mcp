using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Infrastructure.Sql;

public sealed class ServerInformationRepository : IServerInformationRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ServerInformationRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<ServerInformationResult> GetServerInformationAsync()
    {
        const string sql = """
            SELECT
                @@SERVERNAME AS ServerName,
                CONVERT(varchar(128), SERVERPROPERTY('MachineName')) AS MachineName,
                ISNULL(CONVERT(varchar(128), SERVERPROPERTY('InstanceName')), 'MSSQLSERVER') AS InstanceName,
                CONVERT(varchar(128), SERVERPROPERTY('Edition')) AS Edition,
                CONVERT(varchar(128), SERVERPROPERTY('ProductVersion')) AS ProductVersion,
                CONVERT(varchar(128), SERVERPROPERTY('ProductLevel')) AS ProductLevel,
                CONVERT(varchar(128), SERVERPROPERTY('EngineEdition')) AS EngineEdition,
                CONVERT(bit, SERVERPROPERTY('IsClustered')) AS IsClustered,
                @@SPID AS ProcessId,
                sqlserver_start_time AS SqlServerStartTime
            FROM sys.dm_os_sys_info;
            """;

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<ServerInformationResult>(sql);
    }
}