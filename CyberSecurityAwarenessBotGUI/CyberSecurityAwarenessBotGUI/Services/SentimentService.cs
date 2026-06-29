namespace CyberSecurityAwarenessBot.Services
{
    public class SentimentService
    {
        private readonly Dictionary<string, string> _sentimentKeywords = new(StringComparer.OrdinalIgnoreCase)
        {
            { "worried", "worried" }, { "scared", "worried" }, { "anxious", "worried" },
            { "confused", "confused" }, { "overwhelmed", "confused" }, { "unsure", "confused" },
            { "frustrated", "frustrated" }, { "annoyed", "frustrated" }, { "angry", "frustrated" },
            { "curious", "curious" }, { "wondering", "curious" },
            { "happy", "positive" }, { "great", "positive" }, { "thanks", "positive" }
        };

        public string DetectSentiment(string input)
        {
            string lowerInput = input.ToLower();
            foreach (var kvp in _sentimentKeywords) if (lowerInput.Contains(kvp.Key)) return kvp.Value;
            return string.Empty;
        }

        public string GetSentimentPrefix(string sentiment)
        {
            return sentiment switch
            {
                "worried" => "It's completely understandable to feel that way. Cyber threats can be stressful, but learning simple safety steps can help you stay protected. ",
                "confused" => "No problem. I will explain it in a simple way so it is easier to understand. ",
                "frustrated" => "I understand that cybersecurity can feel frustrating sometimes. Let us take it step by step. ",
                "curious" => "That is a great topic to explore. Curiosity helps you become more aware online. ",
                "positive" => "That is great to hear! Here is something useful for you. ",
                _ => string.Empty
            };
        }
    }
}