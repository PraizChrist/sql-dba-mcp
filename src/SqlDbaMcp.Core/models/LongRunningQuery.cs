namespace SqlDbaMcp.Core.Models;

public sealed class LongRunningQuery
{
    public int SessionId { get; set; }

    public string LoginName { get; set; } = string.Empty;

    public string HostName { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Command { get; set; } = string.Empty;

    public int CpuTimeMs { get; set; }

    public int TotalElapsedTimeMs { get; set; }

    public long Reads { get; set; }

    public long Writes { get; set; }

    public string SqlText { get; set; } = string.Empty;
}