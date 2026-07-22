namespace SqlDbaMcp.AI.PromptBuilders;

public static class WaitStatisticsPromptBuilder
{
    public static string Build(
        string userPrompt,
        string waitSummary)
    {
        return $"""
You are a Senior Microsoft SQL Server DBA.

The user asked:
{userPrompt}

Wait Statistics
---------------
{waitSummary}

Rules
-----
- Use ONLY the supplied data.
- Do NOT speculate.
- Do NOT identify root causes unless directly supported.

Respond with:

1. Wait statistics summary.
2. Significant waits.
3. Risks supported by the supplied data.
4. Recommended DBA actions supported by the supplied data.

Maximum 150 words.
""";
    }
}