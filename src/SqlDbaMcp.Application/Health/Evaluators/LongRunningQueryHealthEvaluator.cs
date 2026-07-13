using SqlDbaMcp.Application.LongRunningQueries;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class LongRunningQueryHealthEvaluator : IHealthEvaluator
{
    private readonly ILongRunningQueryService _longRunningQueryService;

    public LongRunningQueryHealthEvaluator(
        ILongRunningQueryService longRunningQueryService)
    {
        _longRunningQueryService = longRunningQueryService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var queries = (await _longRunningQueryService
            .GetLongRunningQueriesAsync())
            .ToList();

        if (queries.Any())
        {
            health.Score -= 15;

            health.OverallStatus = HealthStatus.Warning;

            health.Checks.Add(new HealthCheck
            {
                Name = "Long Running Queries",
                Status = HealthStatus.Warning,
                Message = $"{queries.Count} long-running quer{(queries.Count == 1 ? "y" : "ies")} detected."
            });

            health.Recommendations.Add(
                "Review and optimize long-running queries.");
        }
        else
        {
            health.Checks.Add(new HealthCheck
            {
                Name = "Long Running Queries",
                Status = HealthStatus.Healthy,
                Message = "No long-running queries detected."
            });
        }
    }
}