namespace SqlDbaMcp.Shared.Models;

public sealed class DatabaseInformation
{
    public string Name { get; init; } = string.Empty;

    public string Owner { get; init; } = string.Empty;

    public string State { get; init; } = string.Empty;

    public string RecoveryModel { get; init; } = string.Empty;

    public int CompatibilityLevel { get; init; }

    public decimal SizeMB { get; init; }
}