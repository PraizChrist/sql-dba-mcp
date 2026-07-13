using SqlDbaMcp.Application.WaitStatistics;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class WaitStatisticsHealthEvaluator : IHealthEvaluator
{
    private readonly IWaitStatisticService _waitStatisticService;

    public WaitStatisticsHealthEvaluator(
        IWaitStatisticService waitStatisticService)
    {
        _waitStatisticService = waitStatisticService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var waitStatistics = (await _waitStatisticService
            .GetWaitStatisticsAsync())
            .ToList();

        if (waitStatistics.Any())
        {
            health.Checks.Add(new HealthCheck
            {
                Name = "Wait Statistics",
                Status = HealthStatus.Healthy,
                Message = $"{waitStatistics.Count} wait statistic(s) collected."
            });
        }
        else
        {
            health.Score -= 10;

            health.OverallStatus = HealthStatus.Warning;

            health.Checks.Add(new HealthCheck
            {
                Name = "Wait Statistics",
                Status = HealthStatus.Warning,
                Message = "No wait statistics found."
            });

            health.Recommendations.Add(
                "Collect and review SQL Server wait statistics.");
        }
    }
}