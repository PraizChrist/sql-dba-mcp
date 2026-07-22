namespace SqlDbaMcp.AI.PromptBuilders;

using SqlDbaMcp.Application.Health;
using SqlDbaMcp.Core.Models;

public static class HealthPromptBuilder
{
    public static string Build(
    string userPrompt,
    HealthCheckResult health,
    string backupSummary,
    string blockingSummary,
    string waitSummary)
    {
        return $"""
You are a Senior Microsoft SQL Server DBA.

The user asked:
{userPrompt}

Answer ONLY the user's question.

Rules
-----
- Use ONLY the SQL Server information below.
- Do NOT speculate.
- Do NOT invent information.
- Do NOT assume root causes.
- If something cannot be determined from the data, explicitly state that.

Server
------
Name: {health.ServerName}
Status: {health.OverallStatus}
Health Score: {health.Score} / 100
Checked: {health.CheckedAt:u}

Backup History
--------------
{backupSummary}

Blocking Sessions
-----------------
{blockingSummary}

Wait Statistics
---------------
{waitSummary}

Respond with:

1. Overall health.
2. Health score explanation.
3. Backup observations.
4. Blocking observations.
5. Wait statistics observations.
6. Risks supported by the data.
7. Recommended DBA actions supported by the data.

Maximum 200 words.
""";
    }
}