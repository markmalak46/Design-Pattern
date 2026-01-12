using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    class GoogleDriveAdapter : IVideoPlayer
    {
        private readonly GoogleDriveService _googleDrive;

        public GoogleDriveAdapter(GoogleDriveService googleDrive)
        {
           _googleDrive = googleDrive;   
        }
        public void PlayVideo(string VideoID)
        {
            string videoLink = $"https://drive.google.com/file/d/{VideoID}/preview";

            _googleDrive.streamFromDrive(videoLink);
        }
    }
}
