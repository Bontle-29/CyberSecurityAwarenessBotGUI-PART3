namespace CyberSecurityAwarenessBot.Services
{
    // ✅ QuizQuestion is OUTSIDE QuizService — at namespace level
    public class QuizQuestion
    {
        public string Question { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public int CorrectIndex { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public bool IsTrueFalse { get; set; } = false;
    }

    // ✅ QuizService is a separate class below
    public class QuizService
    {
        private readonly List<QuizQuestion> _questions;
        private int _currentIndex = 0;
        private int _score = 0;
        private bool _isActive = false;

        public bool IsActive => _isActive;
        public int CurrentIndex => _currentIndex;
        public int TotalQuestions => _questions.Count;
        public int Score => _score;

        public QuizService()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "A) Reply with your password", "B) Delete the email", "C) Report it as phishing", "D) Ignore it" },
                    CorrectIndex = 2,
                    Explanation = "Reporting phishing emails helps prevent scams and protects other users."
                },
                new QuizQuestion
                {
                    Question = "True or False: Using the same password for all accounts is safe.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "Using the same password everywhere means one breach exposes all your accounts.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "Which of the following is the safest type of password?",
                    Options = new List<string> { "A) password123", "B) YourBirthDate", "C) Tr0ub4dor&3!", "D) abc123" },
                    CorrectIndex = 2,
                    Explanation = "A mix of uppercase, lowercase, numbers and symbols makes a strong password."
                },
                new QuizQuestion
                {
                    Question = "True or False: HTTPS websites are always completely safe.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "HTTPS encrypts data in transit but does not guarantee the site itself is legitimate.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What does phishing attempt to steal?",
                    Options = new List<string> { "A) Your computer hardware", "B) Personal or login information", "C) Your browser history", "D) Your email storage" },
                    CorrectIndex = 1,
                    Explanation = "Phishing tricks users into providing passwords, banking details, or personal information."
                },
                new QuizQuestion
                {
                    Question = "Which action is SAFEST on public Wi-Fi?",
                    Options = new List<string> { "A) Online banking", "B) Browsing with a VPN", "C) Sharing passwords", "D) Logging into social media" },
                    CorrectIndex = 1,
                    Explanation = "A VPN encrypts your traffic, keeping your data safe on public networks."
                },
                new QuizQuestion
                {
                    Question = "True or False: You should click links in emails to verify if they are real.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "Always navigate directly to websites instead of clicking email links.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What is two-factor authentication (2FA)?",
                    Options = new List<string> { "A) Two passwords for one account", "B) A backup email address", "C) A second verification step beyond a password", "D) Logging in twice" },
                    CorrectIndex = 2,
                    Explanation = "2FA adds an extra layer of security, usually a code sent to your phone."
                },
                new QuizQuestion
                {
                    Question = "True or False: Software updates should be delayed as long as possible.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "Updates patch security vulnerabilities. Delaying them leaves you exposed."
                },
                new QuizQuestion
                {
                    Question = "Which of these is a sign of a phishing email?",
                    Options = new List<string> { "A) It comes from your bank's official domain", "B) It uses your full name", "C) It creates urgency and asks you to click a link", "D) It has no attachments" },
                    CorrectIndex = 2,
                    Explanation = "Creating urgency is a classic phishing tactic to make you act without thinking."
                },
                new QuizQuestion
                {
                    Question = "What should you do before downloading a free app?",
                    Options = new List<string> { "A) Check permissions and reviews", "B) Download immediately", "C) Share it with friends first", "D) Disable your antivirus" },
                    CorrectIndex = 0,
                    Explanation = "Checking permissions and reviews helps identify potentially harmful apps."
                },
                new QuizQuestion
                {
                    Question = "True or False: Social engineering attacks target human psychology rather than software.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 0,
                    Explanation = "Social engineering manipulates people into revealing confidential information.",
                    IsTrueFalse = true
                }
            };
        }

        public QuizQuestion StartQuiz()
        {
            _currentIndex = 0;
            _score = 0;
            _isActive = true;
            return _questions[0];
        }

        public (bool isCorrect, string explanation, QuizQuestion? next) SubmitAnswer(int answerIndex)
        {
            var current = _questions[_currentIndex];
            bool isCorrect = answerIndex == current.CorrectIndex;
            if (isCorrect) _score++;

            _currentIndex++;

            if (_currentIndex >= _questions.Count)
            {
                _isActive = false;
                return (isCorrect, current.Explanation, null);
            }

            return (isCorrect, current.Explanation, _questions[_currentIndex]);
        }

        public string GetFinalFeedback()
        {
            double percent = (double)_score / _questions.Count * 100;
            if (percent >= 80) return $"🏆 Great job! You scored {_score}/{_questions.Count}. You are a cybersecurity pro!";
            if (percent >= 50) return $"👍 Good effort! You scored {_score}/{_questions.Count}. Keep learning to stay safe online!";
            return $"📚 You scored {_score}/{_questions.Count}. Keep learning — review the topics and try again.";
        }
    }
}