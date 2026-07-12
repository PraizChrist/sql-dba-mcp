namespace SqlDbaMcp.Core.Models;

public sealed class WaitStatistic
{
    public string WaitType { get; set; } = string.Empty;

    public long WaitTimeMs { get; set; }

    public long WaitingTasksCount { get; set; }

    public long SignalWaitTimeMs { get; set; }
}