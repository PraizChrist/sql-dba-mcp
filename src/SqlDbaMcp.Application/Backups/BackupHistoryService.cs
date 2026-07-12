using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Backups;

public sealed class BackupHistoryService : IBackupHistoryService
{
    private readonly IBackupHistoryRepository _repository;

    public BackupHistoryService(IBackupHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BackupHistory>> GetBackupHistoryAsync()
    {
        return await _repository.GetBackupHistoryAsync();
    }
}