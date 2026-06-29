using CyberSecurityAwarenessBot.Models;

namespace CyberSecurityAwarenessBot.Services
{
    public class MemoryService
    {
        private readonly UserProfile _userProfile;
        public MemoryService(UserProfile userProfile) => _userProfile = userProfile;

        public void RememberName(string name) => _userProfile.UserName = name;
        public string GetUserName() => string.IsNullOrWhiteSpace(_userProfile.UserName) ? "friend" : _userProfile.UserName;

        public void RememberFavouriteTopic(string topic) => _userProfile.FavouriteTopic = topic;
        public string GetFavouriteTopic() => _userProfile.FavouriteTopic;

        public void RememberLastTopic(string topic) => _userProfile.LastTopicDiscussed = topic;
        public string GetLastTopic() => _userProfile.LastTopicDiscussed;
    }
}