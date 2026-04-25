using System.Diagnostics;

public class Menu
{
    private readonly IDirectoryFunctions _directoryFunctions;
    public Menu()
    {
        _directoryFunctions = new WorkingWithDirectoryAndFiles();
    }
    public void DisplayMenu()
    {
        while (true)
        {
            Console.Clear();
            ShowOptions();
            if (int.TryParse(Console.ReadLine()!, out int option))
            {
                switch (option)
                {
                    case 1:
                        Console.Write("Enter the destination path you'd like to create your folder: ");
                        string path = Console.ReadLine()!;
                        Console.Write("Enter the desired name of your folder: ");
                        string folderName = Console.ReadLine()!;
                        _directoryFunctions.CreateFolder(path, folderName);
                        break;
                    case 2:
                        Console.Write("Enter the full path of the folder you want to delete: ");
                        path = Console.ReadLine()!;
                        _directoryFunctions.DeleteFolder(path);
                        break;
                    case 3:
                        Console.Write("Enter the full path of the folder you intend to rename: ");
                        string oldPath = Console.ReadLine()!;
                        Console.Write("Enter the full path of the new folder and end with the new folder name: ");
                        string newPath = Console.ReadLine()!;
                        _directoryFunctions.RenameFolder(oldPath, newPath);
                        break;
                    case 4:
                        Console.Write("Enter your destination path to add the file: ");
                        string destinationPath = Console.ReadLine()!;
                        Console.Write("Enter the desired name of the file: ");
                        string fileName = Console.ReadLine()!;
                        Console.Write("Enter the extension (eg pdf/jpg): ");
                        string extension = Console.ReadLine()!;
                        _directoryFunctions.CreateFile(destinationPath, fileName, extension);
                        break;
                    case 5:
                        Console.Write("Enter the full path of the file you want to delete: ");
                        path = Console.ReadLine()!;
                        _directoryFunctions.DeleteFile(path);
                        break;
                    case 6:
                        Console.Write("Enter the full path of the file you intend to rename: ");
                        oldPath = Console.ReadLine()!;
                        Console.Write("Enter the full path of the new file and end with the new file name: ");
                        newPath = Console.ReadLine()!;
                        _directoryFunctions.RenameFile(oldPath, newPath);
                        break;
                    case 7:
                        Console.WriteLine(Directory.GetCurrentDirectory()); Console.ReadKey(); break;
                    case 0:
                        return;
                }
            }
        }

    }
    public void ShowOptions()
    {
        Console.WriteLine("Press 1 to create a new folder");
        Console.WriteLine("Press 2 to delete an existing folder");
        Console.WriteLine("Press 3 to rename a folder");
        Console.WriteLine("Press 4 to create a new file");
        Console.WriteLine("Press 5 to delete an existing file");
        Console.WriteLine("Press 6 to rename a file");
        Console.WriteLine("Press 0 to exit the app");
    }
}