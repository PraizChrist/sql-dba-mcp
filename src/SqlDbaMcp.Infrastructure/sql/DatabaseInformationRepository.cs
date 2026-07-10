using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Infrastructure.Sql;

public sealed class DatabaseInformationRepository
    : IDatabaseInformationRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DatabaseInformationRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<DatabaseInformation>> GetDatabasesAsync()
    {
        const string sql = """
            SELECT
                d.name AS Name,
                SUSER_SNAME(d.owner_sid) AS Owner,
                d.state_desc AS State,
                d.recovery_model_desc AS RecoveryModel,
                d.compatibility_level AS CompatibilityLevel,
                CAST(SUM(mf.size) * 8.0 / 1024 AS DECIMAL(18,2)) AS SizeMB
            FROM sys.databases d
            INNER JOIN sys.master_files mf
                ON d.database_id = mf.database_id
            GROUP BY
                d.name,
                d.owner_sid,
                d.state_desc,
                d.recovery_model_desc,
                d.compatibility_level
            ORDER BY d.name;
            """;

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<DatabaseInformation>(sql);
    }
}