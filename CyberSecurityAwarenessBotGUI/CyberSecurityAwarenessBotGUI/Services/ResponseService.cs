namespace CyberSecurityAwarenessBot.Services
{
    public delegate string ResponseDelegate(string input);

    public class ResponseService
    {
        private readonly Dictionary<string, List<string>> _responses;
        private readonly Random _random;

        public ResponseService()
        {
            _random = new Random();
            _responses = new Dictionary<string, List<string>>
            {
                { "password", new List<string> {
                    "Make sure to use strong, unique passwords for each account. Avoid using personal details in your passwords.",
                    "Use strong passwords with uppercase letters, lowercase letters, numbers, and symbols.",
                    "A password manager can help you store strong passwords safely."
                }},
                { "phishing", new List<string> {
                    "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                    "Always check the sender's email address before clicking links.",
                    "Hover over links before clicking to preview the real URL."
                }},
                { "scam", new List<string> {
                    "Online scams often ask for money, passwords, banking details, or OTPs. Never share these with strangers.",
                    "If an offer sounds too good to be true, it may be a scam.",
                    "Government agencies will never call you demanding immediate payment."
                }},
                { "privacy", new List<string> {
                    "Protect your privacy by checking app permissions regularly.",
                    "Avoid sharing too much personal information online.",
                    "Use privacy settings on social media accounts."
                }},
                { "browsing", new List<string> {
                    "Use secure websites that begin with HTTPS.",
                    "Keep your browser updated to patch security vulnerabilities.",
                    "Do not click suspicious pop-ups or adverts."
                }},
                { "wifi", new List<string> {
                    "Public Wi-Fi is unencrypted. Never do banking on public networks without a VPN.",
                    "Change your home router's default admin username and password immediately.",
                    "Disable Wi-Fi auto-connect on your devices."
                }}
            };
        }

        public string GetTopicFromInput(string input)
        {
            input = input.ToLower();
            foreach (var topic in _responses.Keys) if (input.Contains(topic)) return topic;
            if (input.Contains("safe browsing") || input.Contains("browse")) return "browsing";
            if (input.Contains("wi-fi") || input.Contains("wireless") || input.Contains("network")) return "wifi";
            return string.Empty;
        }

        public string GetRandomResponse(string topic)
        {
            ResponseDelegate selector = (string t) => {
                if (_responses.ContainsKey(t)) return _responses[t][_random.Next(_responses[t].Count)];
                return "I'm not sure I understand. Can you try rephrasing?";
            };
            return selector(topic);
        }

        public string GetGeneralResponse(string input, string userName)
        {
            input = input.ToLower();
            if (input.Contains("how are you")) return $"I am doing well, {userName}. I am ready to help you learn about cybersecurity.";
            if (input.Contains("purpose")) return "My purpose is to teach users about cybersecurity risks and safe online behaviour.";
            if (input.Contains("help") || input.Contains("what can i ask")) return "You can ask about passwords, phishing, scams, privacy, or safe browsing.";
            return string.Empty;
        }
    }
}