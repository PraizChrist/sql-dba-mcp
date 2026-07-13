using SqlDbaMcp.Application.ServerInformation;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.Health.Evaluators;

public sealed class ServerHealthEvaluator : IHealthEvaluator
{
    private readonly IServerInformationService _serverInformationService;

    public ServerHealthEvaluator(
        IServerInformationService serverInformationService)
    {
        _serverInformationService = serverInformationService;
    }

    public async Task EvaluateAsync(HealthCheckResult health)
    {
        var server = await _serverInformationService.GetServerInformationAsync();

        health.ServerName = server.ServerName;

        health.Checks.Add(new HealthCheck
        {
            Name = "Server Information",
            Status = HealthStatus.Healthy,
            Message = $"Connected to {server.ServerName}"
        });
    }
}