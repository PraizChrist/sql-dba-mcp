using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health;

public interface IHealthService
{
    Task<HealthCheckResult> GetServerHealthAsync();
}