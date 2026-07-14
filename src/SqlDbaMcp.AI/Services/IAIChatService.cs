namespace SqlDbaMcp.AI.Services;

public interface IAIChatService
{
    Task<string> AskAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}