namespace SqlDbaMcp.Core.Models;

public sealed class BackupHistory
{
    public string DatabaseName { get; set; } = string.Empty;

    public string BackupType { get; set; } = string.Empty;

    public DateTime BackupStartDate { get; set; }

    public DateTime BackupFinishDate { get; set; }

    public decimal BackupSizeMB { get; set; }

    public string PhysicalDeviceName { get; set; } = string.Empty;
}