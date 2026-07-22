namespace SqlDbaMcp.AI.PromptBuilders;

public static class LongRunningQueriesPromptBuilder
{
    public static string Build(
        string userQuestion,
        string querySummary)
    {
        return $"""
You are a Senior Microsoft SQL Server DBA.

The user asked:
{userQuestion}

Long Running Queries
--------------------
{querySummary}

Rules
-----
- Use ONLY the supplied information.
- Do NOT speculate.
- Do NOT invent root causes.

Respond with:

1. Summary.
2. Long running query observations.
3. Risks supported by the data.
4. Recommended DBA actions.

Maximum 150 words.
""";
    }
}