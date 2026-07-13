namespace SqlDbaMcp.Core.Models;

public sealed class HealthCheckResult
{
    public string ServerName { get; set; } = string.Empty;

    public int Score { get; set; }

    public HealthStatus OverallStatus { get; set; }

    public List<HealthCheck> Checks { get; set; } = [];

    public List<string> Recommendations { get; set; } = [];

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}