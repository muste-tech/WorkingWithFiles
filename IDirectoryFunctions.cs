public interface IDirectoryFunctions
{
    void CreateFile(string destinationPath, string fileName, string extension);
    void DeleteFile(string path);
    void RenameFile(string oldPath, string newPath);
    void CreateFolder(string path, string folderName);
    void DeleteFolder(string path);
    void RenameFolder(string oldPath, string newPath);
}