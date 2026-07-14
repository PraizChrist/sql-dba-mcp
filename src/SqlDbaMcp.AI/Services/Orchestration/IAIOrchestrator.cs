namespace SqlDbaMcp.AI.Orchestration;

public interface IAIOrchestrator
{
    Task<string> ProcessAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}