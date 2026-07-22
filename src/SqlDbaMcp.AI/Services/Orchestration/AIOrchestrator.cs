using System.Linq;
using SqlDbaMcp.AI.Intent;
using SqlDbaMcp.AI.PromptBuilders;
using SqlDbaMcp.AI.Services;
using SqlDbaMcp.Application.ActiveSessions;
using SqlDbaMcp.Application.Backups;
using SqlDbaMcp.Application.BlockingSessions;
using SqlDbaMcp.Application.Health;
using SqlDbaMcp.Application.LongRunningQueries;
using SqlDbaMcp.Application.WaitStatistics;

namespace SqlDbaMcp.AI.Orchestration;

public sealed class AIOrchestrator : IAIOrchestrator
{
    private readonly IAIChatService _chatService;
private readonly IHealthService _healthService;
private readonly IBackupHistoryService _backupHistoryService;
private readonly IBlockingSessionService _blockingSessionService;
private readonly IWaitStatisticService _waitStatisticService;
private readonly IActiveSessionService _activeSessionService;
private readonly ILongRunningQueryService _longRunningQueryService;

    public AIOrchestrator(
    IAIChatService chatService,
    IHealthService healthService,
    IBackupHistoryService backupHistoryService,
    IBlockingSessionService blockingSessionService,
    IWaitStatisticService waitStatisticService,
    IActiveSessionService activeSessionService,
    ILongRunningQueryService longRunningQueryService)
{
    _chatService = chatService;
    _healthService = healthService;
    _backupHistoryService = backupHistoryService;
    _blockingSessionService = blockingSessionService;
    _waitStatisticService = waitStatisticService;
    _activeSessionService = activeSessionService;
    _longRunningQueryService = longRunningQueryService;
}

 public async Task<string> ProcessAsync(
    string prompt,
    CancellationToken cancellationToken = default)
{
    var intent = IntentRecognizer.Recognize(prompt);

    return intent switch
    {
        IntentType.Health =>
            await ProcessHealthAsync(prompt, cancellationToken),

        IntentType.BackupHistory =>
            await ProcessBackupHistoryAsync(prompt, cancellationToken),

        IntentType.BlockingSessions =>
            await ProcessBlockingSessionsAsync(prompt, cancellationToken),

        IntentType.WaitStatistics =>
            await ProcessWaitStatisticsAsync(prompt, cancellationToken),

        IntentType.ActiveSessions =>
            await ProcessActiveSessionsAsync(prompt, cancellationToken),

        IntentType.LongRunningQueries =>
            await ProcessLongRunningQueriesAsync(prompt, cancellationToken),

        _ => await _chatService.AskAsync(
            prompt,
            cancellationToken)
    };
}
private async Task<string> ProcessHealthAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var health = await _healthService.GetServerHealthAsync();

    var aiPrompt = HealthPromptBuilder.Build(
        prompt,
        health,
        "Backup information not included.",
        "Blocking information not included.",
        "Wait statistics not included.");

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}

private async Task<string> ProcessBackupHistoryAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var backups = (await _backupHistoryService
        .GetBackupHistoryAsync())
        .Take(10)
        .ToList();

    var summary = backups.Any()
        ? string.Join(
            Environment.NewLine,
            backups.Select(b =>
                $"- Database: {b.DatabaseName}, Type: {b.BackupType}, Completed: {b.BackupFinishDate:u}, Size: {b.BackupSizeMB:N0} MB"))
        : "No backup history found.";

    var aiPrompt = BackupPromptBuilder.Build(
        prompt,
        summary);

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}

private async Task<string> ProcessBlockingSessionsAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var blocking = (await _blockingSessionService
        .GetBlockingSessionsAsync())
        .ToList();

    var summary = blocking.Any()
        ? string.Join(
            Environment.NewLine,
            blocking.Select(b =>
                $"- Session {b.SessionId} blocked by Session {b.BlockingSessionId}"))
        : "No blocking sessions detected.";

    var aiPrompt = BlockingPromptBuilder.Build(
        prompt,
        summary);

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}

private async Task<string> ProcessWaitStatisticsAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var waits = (await _waitStatisticService
        .GetWaitStatisticsAsync())
        .OrderByDescending(w => w.WaitTimeMs)
        .Take(10)
        .ToList();

    var summary = waits.Any()
        ? string.Join(
            Environment.NewLine,
            waits.Select(w =>
                $"- {w.WaitType}: Wait={w.WaitTimeMs:N0} ms, Tasks={w.WaitingTasksCount:N0}"))
        : "No wait statistics found.";

    var aiPrompt = WaitStatisticsPromptBuilder.Build(
        prompt,
        summary);

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}

private async Task<string> ProcessActiveSessionsAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var sessions = (await _activeSessionService
        .GetActiveSessionsAsync())
        .ToList();

    var summary = sessions.Any()
        ? string.Join(
            Environment.NewLine,
            sessions.Select(s =>
                $"- Session {s.SessionId}, Login: {s.LoginName}, Database: {s.DatabaseName}, Status: {s.Status}"))
        : "No active sessions found.";

    var aiPrompt = ActiveSessionsPromptBuilder.Build(
        prompt,
        summary);

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}

private async Task<string> ProcessLongRunningQueriesAsync(
    string prompt,
    CancellationToken cancellationToken)
{
    var queries = (await _longRunningQueryService
        .GetLongRunningQueriesAsync())
        .ToList();

    var summary = queries.Any()
        ? string.Join(
            Environment.NewLine,
            queries.Select(q =>
                $"- Session {q.SessionId}, Login: {q.LoginName}, Database: {q.DatabaseName}, Elapsed: {q.TotalElapsedTimeMs:N0} ms"))
        : "No long running queries found.";

    var aiPrompt = LongRunningQueriesPromptBuilder.Build(
        prompt,
        summary);

    return await _chatService.AskAsync(
        aiPrompt,
        cancellationToken);
}
}
