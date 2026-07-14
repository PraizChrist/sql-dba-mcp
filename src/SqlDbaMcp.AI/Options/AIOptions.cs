namespace SqlDbaMcp.AI.Options;

public sealed class AIOptions
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = string.Empty;

    public string Endpoint { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;
}