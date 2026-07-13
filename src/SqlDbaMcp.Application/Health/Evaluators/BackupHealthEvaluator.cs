using SqlDbaMcp.Application.Backups;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class BackupHealthEvaluator : IHealthEvaluator
{
    private readonly IBackupHistoryService _backupHistoryService;

    public BackupHealthEvaluator(
        IBackupHistoryService backupHistoryService)
    {
        _backupHistoryService = backupHistoryService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var backups = (await _backupHistoryService
            .GetBackupHistoryAsync())
            .ToList();

        if (backups.Any())
        {
            health.Checks.Add(new HealthCheck
            {
                Name = "Backup History",
                Status = HealthStatus.Healthy,
                Message = $"{backups.Count} backup record(s) found."
            });
        }
        else
        {
            health.Score -= 20;

            health.OverallStatus = HealthStatus.Warning;

            health.Checks.Add(new HealthCheck
            {
                Name = "Backup History",
                Status = HealthStatus.Warning,
                Message = "No backup history found."
            });

            health.Recommendations.Add(
                "Verify SQL Server backups are configured.");
        }
    }
}