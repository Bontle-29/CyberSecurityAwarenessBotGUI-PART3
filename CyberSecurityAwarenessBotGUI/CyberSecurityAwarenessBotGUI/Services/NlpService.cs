namespace CyberSecurityAwarenessBot.Services
{
    /// <summary>
    /// Task 3: NLP simulation using keyword detection and string manipulation.
    /// Recognises user intent even when phrased differently.
    /// </summary>
    public class NlpService
    {
        // Keywords mapped to intents
        private readonly Dictionary<string, List<string>> _intentKeywords = new()
        {
            {
                "add_task", new List<string>
                {
                    "add task", "create task", "new task", "add a task", "create a new task",
                    "remind me to", "i need to", "set a task", "make a task", "add reminder",
                    "set reminder", "set a reminder", "remind me about", "add to my list"
                }
            },
            {
                "view_tasks", new List<string>
                {
                    "view tasks", "show tasks", "list tasks", "my tasks", "show my tasks",
                    "what are my tasks", "see tasks", "display tasks", "view my tasks",
                    "show task list", "task list"
                }
            },
            {
                "start_quiz", new List<string>
                {
                    "start quiz", "begin quiz", "play quiz", "take quiz", "quiz me",
                    "test my knowledge", "start the quiz", "i want to take a quiz",
                    "quiz", "start game", "play game", "begin game"
                }
            },
            {
                "show_log", new List<string>
                {
                    "show activity log", "activity log", "show log", "what have you done",
                    "what have you done for me", "show history", "recent actions",
                    "show recent", "log", "show activity", "your actions"
                }
            },
            {
                "show_full_log", new List<string>
                {
                    "show full log", "full log", "full history", "show more", "all actions",
                    "show all log", "complete log"
                }
            }
        };

        /// <summary>
        /// Detects the user's intent from their input.
        /// Returns the intent key, or empty string if not recognised.
        /// </summary>
        public string DetectIntent(string input)
        {
            string lower = input.ToLower().Trim();

            foreach (var intent in _intentKeywords)
                foreach (var keyword in intent.Value)
                    if (lower.Contains(keyword))
                        return intent.Key;

            return string.Empty;
        }

        /// <summary>
        /// Tries to extract a task title from natural language.
        /// e.g. "Remind me to enable 2FA" → "Enable 2FA"
        /// </summary>
        public string ExtractTaskTitle(string input)
        {
            string lower = input.ToLower();

            string[] prefixes = {
                "remind me to ", "remind me about ", "add task ", "add a task ",
                "create task ", "new task ", "set a task ", "set reminder for ",
                "set a reminder for ", "i need to ", "add to my list "
            };

            foreach (var prefix in prefixes)
            {
                int idx = lower.IndexOf(prefix);
                if (idx >= 0)
                {
                    string extracted = input.Substring(idx + prefix.Length).Trim();
                    if (!string.IsNullOrWhiteSpace(extracted))
                        return char.ToUpper(extracted[0]) + extracted.Substring(1);
                }
            }

            // Fallback: return the original input capitalised
            return input.Length > 0 ? char.ToUpper(input[0]) + input.Substring(1) : input;
        }
    }
}