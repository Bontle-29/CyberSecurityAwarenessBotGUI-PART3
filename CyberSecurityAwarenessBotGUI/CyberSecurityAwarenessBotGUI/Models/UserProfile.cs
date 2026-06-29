namespace CyberSecurityAwarenessBot.Models
{
    /// <summary>
    /// Stores user details for memory and recall functionality.
    /// </summary>
    public class UserProfile
    {
        public string UserName { get; set; } = string.Empty;
        public string FavouriteTopic { get; set; } = string.Empty;
        public string LastTopicDiscussed { get; set; } = string.Empty;
    }
}