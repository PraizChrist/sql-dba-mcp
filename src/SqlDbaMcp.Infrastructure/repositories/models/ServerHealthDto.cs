namespace SqlDbaMcp.Infrastructure.Repositories.Health.Models;

internal class ServerHealthDto
{
    public string ServerName { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public DateTime SqlServerStartTime { get; set; }
}