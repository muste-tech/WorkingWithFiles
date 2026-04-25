public class WorkingWithFile
{
    public static void AndFileInfo()
    {
        string path = @"C:\Users\ihsan\Desktop\Squid Game";
        string secondPath = @"C:\Users\ihsan\Desktop\OurPractice";
        File.Copy(@"C:\Users\ihsan\Desktop\Squid Game\Squid.Game.S02E06.1080p.NF.WEB-DL.DDP5.1.Atmos.x264.en.srt", @"C:\Users\ihsan\Desktop");
        if (File.Exists(path))
        {
            Console.WriteLine("Path exists");
        }
        File.ReadAllText(path);
        FileInfo newFileInfo = new FileInfo(path);
        newFileInfo.CopyTo(secondPath);
    }
}