namespace SqlDbaMcp.AI.Intent;

public static class IntentRecognizer
{
    public static IntentType Recognize(string prompt)
    {
        var text = prompt.ToLowerInvariant();

        // ----------------------------
        // Health
        // ----------------------------
        if (text.Contains("health") ||
            text.Contains("healthy") ||
            text.Contains("status") ||
            text.Contains("server") ||
            text.Contains("sql server") ||
            text.Contains("overview") ||
            text.Contains("summary") ||
            text.Contains("report") ||
            text.Contains("analyze") ||
            text.Contains("analysis") ||
            text.Contains("check") ||
            text.Contains("okay"))
        {
            return IntentType.Health;
        }

        // ----------------------------
        // Backup History
        // ----------------------------
        if (text.Contains("backup") ||
            text.Contains("backups") ||
            text.Contains("restore") ||
            text.Contains("recovery"))
        {
            return IntentType.BackupHistory;
        }

        // ----------------------------
        // Blocking Sessions
        // ----------------------------
        if (text.Contains("blocking") ||
            text.Contains("blocked") ||
            text.Contains("blockers") ||
            text.Contains("locks") ||
            text.Contains("locking"))
        {
            return IntentType.BlockingSessions;
        }

        // ----------------------------
        // Wait Statistics
        // ----------------------------
        if (text.Contains("wait") ||
            text.Contains("waits") ||
            text.Contains("wait statistics") ||
            text.Contains("top waits"))
        {
            return IntentType.WaitStatistics;
        }

        // ----------------------------
        // Active Sessions
        // ----------------------------
        if (text.Contains("active session") ||
            text.Contains("active sessions") ||
            text.Contains("sessions") ||
            text.Contains("connections"))
        {
            return IntentType.ActiveSessions;
        }

        // ----------------------------
        // Long Running Queries
        // ----------------------------
        if (text.Contains("long running") ||
            text.Contains("slow query") ||
            text.Contains("slow queries") ||
            text.Contains("expensive query") ||
            text.Contains("expensive queries") ||
            text.Contains("query") ||
            text.Contains("queries"))
        {
            return IntentType.LongRunningQueries;
        }

        return IntentType.Unknown;
    }
}