using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    class YouTubePlayer : IVideoPlayer
    {
        public void PlayVideo(string VideoID)
        {
            Console.WriteLine("Play Video From Youtube");
        }
    }
}
