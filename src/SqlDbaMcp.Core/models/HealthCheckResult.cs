namespace SqlDbaMcp.Core.Models;

public class HealthCheckResult
{
    public string Name { get; set; } = string.Empty;

    public HealthStatus Status { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<string> Findings { get; set; } = [];

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}