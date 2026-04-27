using System.Drawing;

Console.WriteLine("Welcome to our working with files app, by MGQS cohort 4");
Console.WriteLine("Press any key to continue");
Console.ReadLine();

string desktopPath = @"C:\Users\OWNER\OneDrive\Desktop";
string mGQSFolder = $"{desktopPath}/MGQS Folder";
Directory.CreateDirectory(mGQSFolder);
string NewFolder = $"{mGQSFolder}/NewFolder";
Directory.CreateDirectory(NewFolder);

Console.WriteLine($"{mGQSFolder} has been created successfully");
Console.WriteLine($"{NewFolder} has been created successfully");
bool endOperation = false;
FileStream fileStream = null!;
while (!endOperation)
{
    Console.WriteLine("Choose an option below:");
    Console.WriteLine("\n1 to create a file\n2 to delete a file\n3 to create a folder\n4 to delete a folder \n5 Write a text in an existing file  \n6 Copy a txt file into another txt file in the same MGQS folder \n7Copy a  file in MGQS folder into another file in different folder \n 0 to end the app ");
    var numberParse = int.TryParse(Console.ReadLine(), out int option);
        if (!numberParse)
        {
          Console.ForegroundColor = ConsoleColor.Red;
          Console.WriteLine("Input a number from the option above!!!");
          Console.ResetColor();
          Console.ForegroundColor = ConsoleColor.White;
        }
        else
        {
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
               
                //Ensure to validate if this delete works or not. If it doesn't work, it should show an error message
                  try
                  {
                       if (!File.Exists(fileName))
                {
                    
                    Console.ForegroundColor = ConsoleColor.Red;    
                    Console.WriteLine($"File with path {fileName} not found");
                      Console.ResetColor();
                       Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    File.Delete(fileName);
                    Console.WriteLine($"File with path {fileName} deleted succesfully");
                }
                  }
                  catch (Exception ex)
                  {

                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Exception: {ex.Message}");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.White;
                   
                  }  
             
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
                 try
                  {
                       if (!Directory.Exists(folderName))
                {
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                     Console.WriteLine($"File with path {folderName} not found");
                     Console.ResetColor();
                     Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Directory.Delete(folderName);
                    Console.WriteLine($"File with path {folderName} deleted succesfully");
                }
                  }
                  catch (Exception ex)
                  {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Exception: {ex.Message}");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.White;
                    
                   
                  }  
                break;

                //write a case block that can write a text into an existing file
           case 5:
              try
              {
               
                 string  [] files = Directory.GetFiles(mGQSFolder);
                
                if (files.Length == 0)
                {
                  Console.WriteLine("No text file found in the folder") ;
                  return;
                }
                Console.WriteLine("These are the existing File path :");
                for (int i = 0; i < files.Length; i++)
                {
                  Console.WriteLine($"{i+1}. {Path.GetFileName(files[i])}");
                }
               Console.WriteLine("Enter file number to write into ") ;
               int myNum;
               bool Choosefile = int.TryParse(Console.ReadLine(), out myNum );
               if (!(Choosefile))
               {
                Console.WriteLine("Write a number!");
               }
               else
               {
                if (myNum < 1 || myNum > files.Length )
             {
                Console.WriteLine("Invalid selection");
                return;
             }
             
               }
              string seletedFile = files [myNum - 1];
               Console.WriteLine("Write a text into any Existing file below");
                string text = Console.ReadLine();
                File.AppendAllText(seletedFile, Environment.NewLine + text);
                Console.WriteLine("Text save successfully");
             
              }
              catch (Exception ex)
              {
                Console.ForegroundColor = ConsoleColor.Red;
                 Console.WriteLine($"Exception : {ex.Message}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
               
              }
              break;

              
     //write a case block to copy a file inside mgqs folder into another file in the Mgqs folder
        case 6:
               try
              {
               
                  string [] files1 = Directory.GetFiles(mGQSFolder);
                
                if (files1.Length == 0)
                {
                  Console.WriteLine("No text file found in the folder") ;
                  return;
                }
                Console.WriteLine("These are the existing File path :");
                for (int i = 0; i < files1.Length; i++)
                {
                  Console.WriteLine($"{i+1}. {Path.GetFileName(files1[i])}");
                }
               Console.WriteLine("Enter file number to copy  ") ;
               int myNum1;
               bool Choosefile1 = int.TryParse(Console.ReadLine(), out myNum1 );
               if (!Choosefile1)
               {
                Console.WriteLine("Write a number!");
               }

               else
               {
                if (myNum1 < 1 || myNum1 > files1.Length )
             {
                Console.WriteLine("Invalid selection");
                return;
             }

               }
               string seletedFile1 = files1 [myNum1 - 1];
                string  [] files2 = Directory.GetFiles(mGQSFolder);
                
                if (files2.Length == 0)
                {
                  Console.WriteLine("No text file found in the folder") ;
                  return;
                }
                Console.WriteLine("These are the existing File path :");
                for (int i = 0; i < files2.Length; i++)
                {
                  Console.WriteLine($"{i+1}. {Path.GetFileName(files2[i])}");
                }
               Console.WriteLine("Enter file number to copy into ") ;
               int myNum2;
               bool Choosefile2 = int.TryParse(Console.ReadLine(), out myNum2 );
               if (!(Choosefile2))
               {
                Console.WriteLine("Write a number!");
               }
               
               else
               {
                if (myNum2 < 1 || myNum2 > files2.Length )
             {
                Console.WriteLine("Invalid selection");
                return;
             }
               }
               string seletedFile2 = files2 [myNum2 - 1];
             File.Copy(seletedFile1,seletedFile2);
               Console.WriteLine("File copy successfully");
             
              }
              catch (Exception ex)
              {
                
                 Console.ForegroundColor = ConsoleColor.Red;
                 Console.WriteLine($"Exception : {ex.Message}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;

              }
              break;
                 //write a case block to copy a file inside mgqs folder into another file in the newly created folder
            case 7:
                  try
              {
               
                  string [] files4 = Directory.GetFiles(mGQSFolder);
                
                if (files4.Length == 0)
                {
                  Console.WriteLine("No text file found in the folder") ;
                  return;
                }
                Console.WriteLine("These are the existing File path :");
                for (int i = 0; i < files4.Length; i++)
                {
                  Console.WriteLine($"{i+1}. {Path.GetFileName(files4[i])}");
                }
               Console.WriteLine("Enter file number to copy  ") ;
               int myNum4;
               bool Choosefile4 = int.TryParse(Console.ReadLine(), out myNum4 );
               if (!(Choosefile4))
               {
                Console.WriteLine("Write a number!");
               }

               else
               {
                if (myNum4 < 1 || myNum4 > files4.Length )
             {
                Console.WriteLine("Invalid selection");
                return;
             }

               }
               string seletedFile4 = files4 [myNum4 - 1];

                string  [] files5 = Directory.GetFiles(NewFolder);
                
                if (files5.Length == 0)
                {
                  Console.WriteLine("No text file found in the folder") ;
                  return;
                }
                Console.WriteLine("These are the existing File path :");
                for (int i = 0; i < files5.Length; i++)
                {
                  Console.WriteLine($"{i+1}. {Path.GetFileName(files5[i])}");
                }
               Console.WriteLine("Enter file number to copy into ") ;
               int myNum5;
               bool Choosefile5 = int.TryParse(Console.ReadLine(), out myNum5 );
               if (!(Choosefile5))
               {
                Console.WriteLine("Write a number!");
               }
               
               else
               {
                if (myNum5 < 1 || myNum5 > files5.Length )
             {
                Console.WriteLine("Invalid selection");
                return;
             }
               }
               string seletedFile5 = files5 [myNum5 - 1];
             File.Copy(seletedFile4,seletedFile5);
               Console.WriteLine("File copy successfully");
             
              }
              catch (Exception ex)
              {
                
                  Console.ForegroundColor = ConsoleColor.Red;
                 Console.WriteLine($"Exception : {ex.Message}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
              }
              break;
        }
    }
    catch(Exception ex)
    {
        Console.WriteLine($"There is an Exception:\n{ex.Message}");
    }

    Console.WriteLine("Click any button to continue");
    Console.ReadLine();
    Console.Clear();
    
    
   
}


Console.WriteLine("End of app! Hope you enjoyed using our app! Don't forget to come back for more experience");
}