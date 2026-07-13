using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public interface IHealthEvaluator
{
    Task EvaluateAsync(HealthCheckResult health);
}