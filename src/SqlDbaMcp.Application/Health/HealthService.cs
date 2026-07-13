using SqlDbaMcp.Application.Health.Evaluators;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health;

public sealed class HealthService : IHealthService
{
    private readonly IEnumerable<IHealthEvaluator> _evaluators;

    public HealthService(IEnumerable<IHealthEvaluator> evaluators)
    {
        _evaluators = evaluators;
    }

    public async Task<HealthCheckResult> GetServerHealthAsync()
    {
        var health = new HealthCheckResult
        {
            ServerName = "Unknown",
            Score = 100,
            OverallStatus = HealthStatus.Healthy,
            CheckedAt = DateTime.UtcNow
        };

        foreach (var evaluator in _evaluators)
        {
            await evaluator.EvaluateAsync(health);
        }

        return health;
    }
}