using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health;

public sealed class HealthService : IHealthService
{
    private readonly IHealthRepository _repository;

    public HealthService(IHealthRepository repository)
    {
        _repository = repository;
    }

    public Task<HealthCheckResult> GetServerHealthAsync()
    {
        return _repository.GetServerHealthAsync();
    }
}