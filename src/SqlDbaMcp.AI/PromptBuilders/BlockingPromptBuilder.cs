namespace SqlDbaMcp.AI.PromptBuilders;

public static class BlockingPromptBuilder
{
    public static string Build(
        string userPrompt,
        string blockingSummary)
    {
        return $"""
You are a Senior Microsoft SQL Server DBA.

The user asked:
{userPrompt}

Blocking Sessions
-----------------
{blockingSummary}

Rules
-----
- Use ONLY the supplied data.
- Do NOT speculate.

Respond with:

1. Blocking summary.
2. Risks supported by the supplied data.
3. Recommended DBA actions supported by the supplied data.

Maximum 150 words.
""";
    }
}