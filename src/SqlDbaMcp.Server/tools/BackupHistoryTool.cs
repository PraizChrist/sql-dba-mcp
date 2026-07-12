using ModelContextProtocol.Server;
using SqlDbaMcp.Application.Backups;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class BackupHistoryTool
{
    private readonly IBackupHistoryService _service;

    public BackupHistoryTool(IBackupHistoryService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetBackupHistory()
    {
        return await _service.GetBackupHistoryAsync();
    }
}