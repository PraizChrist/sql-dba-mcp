using SqlDbaMcp.AI.Services;
using SqlDbaMcp.Application.Health;
using SqlDbaMcp.Application.Backups;
using SqlDbaMcp.Application.BlockingSessions;

namespace SqlDbaMcp.AI.Orchestration;

public sealed class AIOrchestrator : IAIOrchestrator
{
    private readonly IAIChatService _chatService;
    private readonly IHealthService _healthService;
    private readonly IBackupHistoryService _backupHistoryService;
    private readonly IBlockingSessionService _blockingSessionService;

    public AIOrchestrator(
        IAIChatService chatService,
        IHealthService healthService,
        IBackupHistoryService backupHistoryService,
        IBlockingSessionService blockingSessionService)
    {
        _chatService = chatService;
        _healthService = healthService;
        _backupHistoryService = backupHistoryService;
        _blockingSessionService = blockingSessionService;
    }

 public async Task<string> ProcessAsync(
    string prompt,
    CancellationToken cancellationToken = default)
{
    if (prompt.Contains("health", StringComparison.OrdinalIgnoreCase))
    {
        var health = await _healthService.GetServerHealthAsync();

        return $"""
            Server: {health.ServerName}
            Status: {health.OverallStatus}
            Score: {health.Score}
            Checked: {health.CheckedAt:u}
            """;
    }

    return await _chatService.AskAsync(
        prompt,
        cancellationToken);
}
}