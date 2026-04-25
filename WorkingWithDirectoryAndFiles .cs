using System.IO;

public class WorkingWithDirectoryAndFiles : IDirectoryFunctions
{
    public void CreateFolder(string path, string folderName)
    {
        if (Directory.Exists($@"{path}\{folderName}"))
        {
            Console.WriteLine($"Folder {path} already exists! Try using another name.");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }
        
        try
        {
            Directory.CreateDirectory($@"{path}\{folderName}");
            Console.WriteLine($"Folder {folderName} created successfully!");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (!Directory.Exists($@"{path}\{folderName}"))
            {
                Console.WriteLine($"Folder {folderName} could not be created!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
        
    }
    public void DeleteFolder(string path)
    {
        if (!Directory.Exists(path))
        {
            Console.WriteLine("Cannot find specified folder! Try looking for another file to delete or check file name correctly");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }

        try
        {
            Directory.Delete(path);
            Console.WriteLine($"Folder {path} deleted successfully!");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (Directory.Exists($@"{path}"))
            {
                Console.WriteLine($"Folder {path} could not be deleted!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }
    }
    public void RenameFolder(string oldPath, string newPath)
    {
        if (!Directory.Exists(oldPath) || Directory.Exists(newPath))
        {
            Console.WriteLine($"Process failed! Folder {oldPath} could not be found or there is an existing folder {newPath}");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
            return;
        }

        try
        {
            Directory.Move(oldPath, newPath);
            Console.WriteLine($"Folder {oldPath} renamed successfully to path {newPath}");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (Directory.Exists($@"{oldPath}"))
            {
                Console.WriteLine($"Folder {oldPath} could not be renamed!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

    }

    public void CreateFile(string destinationPath, string fileName, string extension)
    {
        if (File.Exists($@"{destinationPath}\{fileName}.{extension}"))
        {
            Console.WriteLine($"File {fileName}.{extension} already exist in this directory");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }
        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            Console.WriteLine("Your path name cannot be empty");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }

        try
        {
            File.Create($@"{destinationPath}\{fileName}.{extension}");
            Console.WriteLine($"File {fileName}.{extension} created successfully!");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (!File.Exists($@"{destinationPath}\{fileName}.{extension}"))
            {
                Console.WriteLine($"File {fileName}.{extension} could not be created!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
    }
    public void DeleteFile(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"Could not find file with path {path}");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }

        try
        {
            File.Delete(path);
            Console.WriteLine($"File {path} deleted successfully!");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (File.Exists($@"{path}"))
            {
                Console.WriteLine($"File {path} could not be deleted!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }
    }
    public void RenameFile(string oldPath, string newPath)
    {
        if (!File.Exists(oldPath) || Directory.Exists(newPath))
        {
            Console.WriteLine($"Process failed! File {oldPath} could not be found or there is an existing file {newPath}");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
            return;
        }

        try
        {
            File.Move(oldPath, newPath);
            Console.WriteLine($"File {oldPath} renamed successfully to path {newPath}");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }
        catch (Exception)
        {
            Console.WriteLine("Process failed due to invalid input. Please try again!");
            if (File.Exists($@"{oldPath}"))
            {
                Console.WriteLine($"File {oldPath} could not be renamed!");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
    }
}