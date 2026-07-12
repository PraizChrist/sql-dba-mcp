using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IBackupHistoryRepository
{
    Task<IEnumerable<BackupHistory>> GetBackupHistoryAsync();
}