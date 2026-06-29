using System.Media;
using System.Runtime.InteropServices;

namespace CyberSecurityAwarenessBot.Services
{
    public class AudioPlayer
    {
        public void PlayGreeting()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "greeting.wav");
                if (File.Exists(path))
                {
                    using SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
            }
            catch { /* Silent fail */ }
        }
    }
}