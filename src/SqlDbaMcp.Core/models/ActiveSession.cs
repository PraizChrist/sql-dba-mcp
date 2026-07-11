namespace SqlDbaMcp.Core.Models;

public sealed class ActiveSession
{
    public short SessionId { get; set; }

    public string LoginName { get; set; } = string.Empty;

    public string HostName { get; set; } = string.Empty;

    public string ProgramName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Command { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = string.Empty;

    public int CpuTime { get; set; }

    public int Reads { get; set; }

    public int Writes { get; set; }

    public DateTime LoginTime { get; set; }
}