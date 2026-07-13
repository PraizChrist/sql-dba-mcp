using SqlDbaMcp.Application.BlockingSessions;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class BlockingHealthEvaluator : IHealthEvaluator
{
    private readonly IBlockingSessionService _blockingSessionService;

    public BlockingHealthEvaluator(
        IBlockingSessionService blockingSessionService)
    {
        _blockingSessionService = blockingSessionService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var blockingSessions = (await _blockingSessionService
            .GetBlockingSessionsAsync())
            .ToList();

        if (blockingSessions.Any())
        {
            health.Score -= 20;

            health.OverallStatus = HealthStatus.Warning;

            health.Checks.Add(new HealthCheck
            {
                Name = "Blocking Sessions",
                Status = HealthStatus.Warning,
                Message = $"{blockingSessions.Count} blocking session(s) detected."
            });

            health.Recommendations.Add(
                "Investigate blocking sessions to reduce database contention.");
        }
        else
        {
            health.Checks.Add(new HealthCheck
            {
                Name = "Blocking Sessions",
                Status = HealthStatus.Healthy,
                Message = "No blocking sessions detected."
            });
        }
    }
}