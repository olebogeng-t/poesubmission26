using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityChatbot
{
    public class AudioPlayer
    {
        public void PlaySound(string filePath)
        {
            SoundPlayer player = new SoundPlayer(filePath);
            player.Load();
            player.PlaySync();
        }

    }
}
