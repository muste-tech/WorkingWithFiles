Console.WriteLine("Welcome to our working with files app, by MGQS cohort 4");
Console.WriteLine("Press any key to continue");
Console.ReadLine();

string desktopPath = @"C:\Users\ihsan\Desktop";
string mGQSTeachingPath = $@"{desktopPath}\MGQSTeaching";
string workingFilePath = $@"{mGQSTeachingPath}\WorkingWithFiles";
string mGQSFolder = $"{desktopPath}/MGQS Folder";

Directory.CreateDirectory(mGQSFolder);
Console.WriteLine($"{mGQSFolder} has been created successfully");

bool endOperation = false;
FileStream fileStream = null!;
while (!endOperation)
{
    Console.WriteLine("Choose an option below:");
    Console.WriteLine("1 to create a file\n2 to delete a file\n3 to create a folder\n4 to delete a folder\n0 to end the app");
    var numberParse = int.TryParse(Console.ReadLine(), out int option);

    try
    {
        switch (option)
        {
            case 1:
                Console.WriteLine("Type the name of your file below (remember to put the extension at the end)");
                string fileName = $"{mGQSFolder}/{Console.ReadLine()}";
                fileStream = File.Create(fileName);
                Console.WriteLine($"File with path {fileName} created successfully!");
                fileStream.Close();
                break;
            case 2:
                Console.WriteLine("Type the name of the file to delete in MGQS Folder");
                fileName = $"{mGQSFolder}/{Console.ReadLine()}";
                File.Delete(fileName);
                //Ensure to validate if this delete works or not. If it doesn't work, it should show an error message
                break;
            case 3:
                Console.WriteLine("Type the name of folder to create");
                string folderName = $"{mGQSFolder}/{Console.ReadLine()}";
                Directory.CreateDirectory(folderName);
                Console.WriteLine($"Folder with path {folderName} created successfully!");
                break;
            case 4:
                Console.WriteLine("Type the name of folder to delete in your app");
                folderName = $"{mGQSFolder}/{Console.ReadLine()}";
                Directory.Delete(folderName);
                Console.WriteLine($"Folder with path {folderName} deleted successfuly!");
                //Ensure to validate if this delete works or not. If it doesn't work, it should show an error message
                break;
            case 0:
                endOperation = true;
                Console.WriteLine("Operation has been ended successfully!");
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid input, please choose an option again");
                Console.ForegroundColor = ConsoleColor.White;
                break;
        }
    }
    catch(Exception ex)
    {
        Console.WriteLine($"There is an Exception:\n{ex}");
    }

    Console.WriteLine("Click any button to continue");
    Console.ReadLine();
    Console.Clear();
    //write a case block that can write a text into an existing file
    //create another folder inside mgqsfolder
    //write a case block to copy a txt file inside mgqs folder into another txt file in same mgqs folder
    //write a case block to copy a file inside mgqs folder into another file in the newly created folder
}


Console.WriteLine("End of app! Hope you enjoyed using our app! Don't forget to come back for more experience");