namespace SqlDbaMcp.Shared.Models;

public sealed class ServerInformationResult
{
    public string ServerName { get; init; } = string.Empty;

    public string MachineName { get; init; } = string.Empty;

    public string InstanceName { get; init; } = string.Empty;

    public string Edition { get; init; } = string.Empty;

    public string ProductVersion { get; init; } = string.Empty;

    public string ProductLevel { get; init; } = string.Empty;

    public string EngineEdition { get; init; } = string.Empty;

    public bool IsClustered { get; init; }

    public int ProcessId { get; init; }

    public DateTime SqlServerStartTime { get; init; }
}