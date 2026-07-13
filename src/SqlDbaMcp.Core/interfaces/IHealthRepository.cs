using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IHealthRepository
{
    Task<HealthCheckResult> GetServerHealthAsync();
}