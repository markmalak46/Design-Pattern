namespace Adapter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IVideoPlayer youtubePlayer = new YouTubePlayer();
            youtubePlayer.PlayVideo("15258");

            GoogleDriveService googleDrive = new GoogleDriveService();
            IVideoPlayer googleDriveAdapter = new GoogleDriveAdapter(googleDrive);

            googleDriveAdapter.PlayVideo("35426");

        }
    }
}
