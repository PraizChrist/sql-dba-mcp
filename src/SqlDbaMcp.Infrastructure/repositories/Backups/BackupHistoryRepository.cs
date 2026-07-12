using Dapper;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.Repositories.Backups;

public sealed class BackupHistoryRepository
    : IBackupHistoryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public BackupHistoryRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<BackupHistory>> GetBackupHistoryAsync()
    {
        const string sql = @"
SELECT TOP (100)
    bs.database_name AS DatabaseName,
    CASE bs.type
        WHEN 'D' THEN 'Full'
        WHEN 'I' THEN 'Differential'
        WHEN 'L' THEN 'Transaction Log'
        ELSE bs.type
    END AS BackupType,
    bs.backup_start_date AS BackupStartDate,
    bs.backup_finish_date AS BackupFinishDate,
    CAST(bs.backup_size / 1048576.0 AS DECIMAL(18,2)) AS BackupSizeMB,
    bmf.physical_device_name AS PhysicalDeviceName
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf
    ON bs.media_set_id = bmf.media_set_id
ORDER BY bs.backup_finish_date DESC;";
        
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<BackupHistory>(sql);
    }
}