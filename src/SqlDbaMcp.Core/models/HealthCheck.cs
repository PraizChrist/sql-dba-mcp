namespace SqlDbaMcp.Core.Models;

public sealed class HealthCheck
{
    public string Name { get; set; } = string.Empty;

    public HealthStatus Status { get; set; }

    public string Message { get; set; } = string.Empty;
}