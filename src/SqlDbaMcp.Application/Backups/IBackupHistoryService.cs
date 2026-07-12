using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Backups;

public interface IBackupHistoryService
{
    Task<IEnumerable<BackupHistory>> GetBackupHistoryAsync();
}