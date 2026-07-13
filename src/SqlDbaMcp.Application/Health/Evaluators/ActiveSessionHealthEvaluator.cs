using SqlDbaMcp.Application.ActiveSessions;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class ActiveSessionHealthEvaluator : IHealthEvaluator
{
    private readonly IActiveSessionService _activeSessionService;

    public ActiveSessionHealthEvaluator(
        IActiveSessionService activeSessionService)
    {
        _activeSessionService = activeSessionService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var activeSessions = (await _activeSessionService
            .GetActiveSessionsAsync())
            .ToList();

        if (activeSessions.Any())
        {
            health.Checks.Add(new HealthCheck
            {
                Name = "Active Sessions",
                Status = HealthStatus.Healthy,
                Message = $"{activeSessions.Count} active session(s) found."
            });
        }
        else
        {
            health.Score -= 5;

            health.Checks.Add(new HealthCheck
            {
                Name = "Active Sessions",
                Status = HealthStatus.Warning,
                Message = "No active sessions detected."
            });

            health.Recommendations.Add(
                "Verify SQL Server is receiving client connections.");
        }
    }
}