namespace CyberSecurityAwarenessBot.Services
{
    /// <summary>
    /// Task 4: Records chatbot actions with timestamps for the activity log.
    /// </summary>
    public class ActivityLogService
    {
        private readonly List<string> _log = new();
        private const int MaxDisplayEntries = 10;

        /// <summary>
        /// Adds an action entry to the log with a timestamp.
        /// </summary>
        public void Log(string action)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {action}";
            _log.Add(entry);
        }

        /// <summary>
        /// Returns the last 10 log entries formatted as a numbered list.
        /// </summary>
        public string GetRecentLog()
        {
            if (_log.Count == 0)
                return "No actions have been recorded yet.";

            var recent = _log.TakeLast(MaxDisplayEntries).ToList();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Here is a summary of recent actions:");
            for (int i = 0; i < recent.Count; i++)
                sb.AppendLine($"  {i + 1}. {recent[i]}");
            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Returns all log entries for the full log view.
        /// </summary>
        public string GetFullLog()
        {
            if (_log.Count == 0)
                return "The activity log is empty.";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Full Activity Log ({_log.Count} entries):");
            for (int i = 0; i < _log.Count; i++)
                sb.AppendLine($"  {i + 1}. {_log[i]}");
            return sb.ToString().TrimEnd();
        }
    }
}