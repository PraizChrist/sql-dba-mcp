namespace SqlDbaMcp.Core.Models;

public sealed class BlockingSession
{
    public int SessionId { get; set; }

    public int BlockingSessionId { get; set; }

    public string LoginName { get; set; } = string.Empty;

    public string HostName { get; set; } = string.Empty;

    public string ProgramName { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Command { get; set; } = string.Empty;

    public int WaitTimeMs { get; set; }
}