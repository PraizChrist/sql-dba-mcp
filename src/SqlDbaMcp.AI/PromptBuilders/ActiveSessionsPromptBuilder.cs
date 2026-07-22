namespace SqlDbaMcp.AI.PromptBuilders;

public static class ActiveSessionsPromptBuilder
{
    public static string Build(
        string userPrompt,
        string sessionSummary)
    {
        return $"""
You are a Senior Microsoft SQL Server DBA.

The user asked:
{userPrompt}

Active Sessions
---------------
{sessionSummary}

Rules
-----
- Use ONLY the supplied data.
- Do NOT speculate.
- Do NOT invent information.

Respond with:

1. Active session summary.
2. Interesting observations.
3. Risks supported by the supplied data.
4. Recommended DBA actions.

Maximum 150 words.
""";
    }
}