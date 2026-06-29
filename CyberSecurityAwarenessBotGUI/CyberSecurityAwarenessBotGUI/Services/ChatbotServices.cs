using CyberSecurityAwarenessBot.Models;

namespace CyberSecurityAwarenessBot.Services
{
    /// <summary>
    /// Central chatbot service. Integrates NLP, tasks, quiz, activity log,
    /// sentiment detection, and memory from Parts 1 and 2.
    /// </summary>
    public class ChatbotService
    {
        private readonly UserProfile _userProfile;
        private readonly MemoryService _memoryService;
        private readonly SentimentService _sentimentService;
        private readonly ResponseService _responseService;
        private readonly NlpService _nlpService;
        private readonly QuizService _quizService;
        private readonly DatabaseService _dbService;
        private readonly ActivityLogService _activityLog;

        private string _currentTopic = string.Empty;

        // State for multi-turn task creation
        private bool _awaitingReminderConfirm = false;
        private string _pendingTaskTitle = string.Empty;
        private string _pendingTaskDescription = string.Empty;

        public ChatbotService()
        {
            _userProfile = new UserProfile();
            _memoryService = new MemoryService(_userProfile);
            _sentimentService = new SentimentService();
            _responseService = new ResponseService();
            _nlpService = new NlpService();
            _quizService = new QuizService();
            _dbService = new DatabaseService();
            _activityLog = new ActivityLogService();
        }

        public string StartBot()
        {
            string dbStatus = _dbService.TestConnection()
                ? "✅ Database connected successfully."
                : "⚠️ Database not connected. Tasks will not be saved. Check your MySQL settings.";

            return $"Hello! Welcome to the Cybersecurity Awareness Bot.\n{dbStatus}\n\nPlease enter your name by typing: my name is yourname";
        }

        public string ProcessInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Please type something so I can assist you.";

            input = input.Trim();
            string lowerInput = input.ToLower();

            // ── Handle active quiz answers ──
            if (_quizService.IsActive)
                return HandleQuizAnswer(input);

            // ── Handle awaiting reminder confirmation ──
            if (_awaitingReminderConfirm)
                return HandleReminderConfirmation(input);

            // ── Part 1 & 2: Name capture ──
            if (lowerInput.StartsWith("my name is"))
            {
                string name = input.Substring(10).Trim();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
                    _memoryService.RememberName(name);
                    _activityLog.Log($"User identified as '{name}'.");
                    return $"Nice to meet you, {_memoryService.GetUserName()}! You can ask me about passwords, phishing, scams, privacy, safe browsing, tasks, or the quiz.";
                }
            }

            // ── Part 1 & 2: Interest capture ──
            if (lowerInput.Contains("i am interested in") || lowerInput.Contains("i'm interested in"))
            {
                string topic = ExtractInterest(input);
                _memoryService.RememberFavouriteTopic(topic);
                _memoryService.RememberLastTopic(topic);
                _currentTopic = topic;
                _activityLog.Log($"User expressed interest in '{topic}'.");
                return $"Great, {_memoryService.GetUserName()}! I will remember that you are interested in {topic}. {GetTopicTip(topic)}";
            }

            // ── Part 1 & 2: Memory recall ──
            if (lowerInput.Contains("remember my topic"))
            {
                string favourite = _memoryService.GetFavouriteTopic();
                if (!string.IsNullOrWhiteSpace(favourite))
                    return $"I remember that you are interested in {favourite}. Here is a tip: {GetTopicTip(favourite)}";
                return "I do not have a favourite topic saved yet. Try: I am interested in privacy.";
            }

            // ── Part 1 & 2: Follow-up tips ──
            if (lowerInput.Contains("another tip") || lowerInput.Contains("tell me more") ||
                lowerInput.Contains("explain more") || lowerInput.Contains("give me another"))
            {
                if (!string.IsNullOrWhiteSpace(_currentTopic))
                    return $"Here is another tip about {_currentTopic}: {_responseService.GetRandomResponse(_currentTopic)}";
                return "Please first ask about a topic: passwords, phishing, scams, privacy, or safe browsing.";
            }

            // ── NLP Intent Detection (Task 3) ──
            string intent = _nlpService.DetectIntent(input);

            if (intent == "add_task") return HandleAddTask(input);
            if (intent == "view_tasks") return HandleViewTasks();
            if (intent == "start_quiz") return HandleStartQuiz();
            if (intent == "show_log") return _activityLog.GetRecentLog();
            if (intent == "show_full_log") return _activityLog.GetFullLog();

            // ── Sentiment + Topic detection (Part 2) ──
            string sentiment = _sentimentService.DetectSentiment(input);
            string sentimentPrefix = _sentimentService.GetSentimentPrefix(sentiment);
            string topicDetected = _responseService.GetTopicFromInput(input);

            if (!string.IsNullOrWhiteSpace(topicDetected))
            {
                _currentTopic = topicDetected;
                _memoryService.RememberLastTopic(topicDetected);
                return sentimentPrefix + _responseService.GetRandomResponse(topicDetected) + BuildPersonalisedSuffix(topicDetected);
            }

            if (!string.IsNullOrWhiteSpace(sentiment) && !string.IsNullOrWhiteSpace(_currentTopic))
                return sentimentPrefix + $"Let me share more about {_currentTopic}: " + _responseService.GetRandomResponse(_currentTopic);

            // ── General responses ──
            string general = _responseService.GetGeneralResponse(input, _memoryService.GetUserName());
            if (!string.IsNullOrWhiteSpace(general)) return sentimentPrefix + general;

            if (lowerInput.Contains("bye") || lowerInput.Contains("goodbye") || lowerInput.Contains("exit"))
                return $"Stay safe online, {_memoryService.GetUserName()}! Goodbye!";

            return "I'm not sure I understood that. Try asking about passwords, phishing, scams, tasks, quiz, or type 'show activity log'.";
        }

        // ─────────────────────────────────────────────
        // TASK 1: Task Assistant
        // ─────────────────────────────────────────────

        private string HandleAddTask(string input)
        {
            string title = _nlpService.ExtractTaskTitle(input);
            string description = $"Cybersecurity task: {title}. Completing this task will help improve your online security.";

            _pendingTaskTitle = title;
            _pendingTaskDescription = description;
            _awaitingReminderConfirm = true;

            _activityLog.Log($"Task creation started: '{title}'.");
            return $"Task noted: \"{title}\".\nDescription: {description}\n\nWould you like to set a reminder? If yes, type the number of days (e.g. '3 days') or a date (e.g. '2025-12-01'). Type 'no' to skip.";
        }

        private string HandleReminderConfirmation(string input)
        {
            _awaitingReminderConfirm = false;
            string reminder = string.Empty;

            string lower = input.ToLower().Trim();
            if (lower != "no" && lower != "skip" && !string.IsNullOrWhiteSpace(lower))
                reminder = input.Trim();

            var task = new TaskItem
            {
                Title = _pendingTaskTitle,
                Description = _pendingTaskDescription,
                ReminderDate = reminder
            };

            bool saved = _dbService.AddTask(task);

            string reminderMsg = string.IsNullOrWhiteSpace(reminder)
                ? "No reminder set."
                : $"Reminder set for: {reminder}.";

            if (saved)
            {
                _activityLog.Log($"Task added to DB: '{_pendingTaskTitle}'. {reminderMsg}");
                return $"✅ Task saved! \"{_pendingTaskTitle}\" has been added to your task list. {reminderMsg}";
            }
            else
            {
                _activityLog.Log($"Task saved in memory only (DB error): '{_pendingTaskTitle}'.");
                return $"⚠️ Task noted in memory (database unavailable). \"{_pendingTaskTitle}\". {reminderMsg}";
            }
        }

        private string HandleViewTasks()
        {
            var tasks = _dbService.GetAllTasks();
            _activityLog.Log("User viewed task list.");

            if (tasks.Count == 0)
                return "You have no tasks yet. Try saying: 'Add task - Enable two-factor authentication'.";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Here are your cybersecurity tasks ({tasks.Count} total):");
            foreach (var t in tasks)
            {
                string status = t.IsCompleted ? "✅ Done" : "⏳ Pending";
                string reminder = string.IsNullOrWhiteSpace(t.ReminderDate) ? "No reminder" : $"Reminder: {t.ReminderDate}";
                sb.AppendLine($"  [{t.Id}] {status} | {t.Title}");
                sb.AppendLine($"       {t.Description}");
                sb.AppendLine($"       {reminder} | Added: {t.CreatedAt:yyyy-MM-dd HH:mm}");
            }
            sb.AppendLine("\nTo complete a task type: 'complete task 1' (use the task ID).");
            sb.AppendLine("To delete a task type: 'delete task 1'.");
            return sb.ToString().TrimEnd();
        }

        // ─────────────────────────────────────────────
        // TASK 2: Quiz
        // ─────────────────────────────────────────────

        private string HandleStartQuiz()
        {
            var firstQuestion = _quizService.StartQuiz();
            _activityLog.Log("Quiz started.");
            return FormatQuestion(firstQuestion, 1);
        }

        private string HandleQuizAnswer(string input)
        {
            string lower = input.ToLower().Trim();
            int answerIndex = -1;

            if (lower.StartsWith("a)") || lower == "a") answerIndex = 0;
            else if (lower.StartsWith("b)") || lower == "b") answerIndex = 1;
            else if (lower.StartsWith("c)") || lower == "c") answerIndex = 2;
            else if (lower.StartsWith("d)") || lower == "d") answerIndex = 3;
            else if (lower == "true" || lower == "1") answerIndex = 0;
            else if (lower == "false" || lower == "2") answerIndex = 1;

            if (answerIndex == -1)
                return "Please answer with A, B, C, or D (or True/False for true/false questions).";

            int questionNumber = _quizService.CurrentIndex + 1;
            var (isCorrect, explanation, nextQuestion) = _quizService.SubmitAnswer(answerIndex);

            string feedback = isCorrect
                ? $"✅ Correct! {explanation}"
                : $"❌ Incorrect. {explanation}";

            if (nextQuestion == null)
            {
                // Quiz complete
                _activityLog.Log($"Quiz completed. Score: {_quizService.Score}/{_quizService.TotalQuestions}.");
                return $"{feedback}\n\n{_quizService.GetFinalFeedback()}\n\nType 'start quiz' to try again!";
            }

            return $"{feedback}\n\n{FormatQuestion(nextQuestion, questionNumber + 1)}";
        }

        private string FormatQuestion(QuizQuestion q, int number)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"🔐 Question {number}/{_quizService.TotalQuestions}:");
            sb.AppendLine(q.Question);
            foreach (var opt in q.Options)
                sb.AppendLine($"  {opt}");
            sb.Append("Type your answer (A, B, C, or D):");
            return sb.ToString();
        }

        // ─────────────────────────────────────────────
        // Helpers from Part 1 & 2
        // ─────────────────────────────────────────────

        private string ExtractInterest(string input)
        {
            string l = input.ToLower();
            if (l.Contains("privacy")) return "privacy";
            if (l.Contains("password")) return "password";
            if (l.Contains("phishing")) return "phishing";
            if (l.Contains("scam")) return "scam";
            if (l.Contains("browsing")) return "browsing";
            if (l.Contains("wifi") || l.Contains("wi-fi")) return "wifi";
            return "cybersecurity";
        }

        private string GetTopicTip(string topic) => _responseService.GetRandomResponse(topic);

        private string BuildPersonalisedSuffix(string topic)
        {
            string f = _memoryService.GetFavouriteTopic();
            if (!string.IsNullOrWhiteSpace(f) && f.Equals(topic, StringComparison.OrdinalIgnoreCase))
                return $" As someone interested in {f}, this is especially important for you, {_memoryService.GetUserName()}!";
            return string.Empty;
        }
    }
}