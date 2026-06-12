using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== File Move & Folder Cleanup Script ===");
        Console.Write("Enter the full path to the root folder: ");

        string rootDirectory = Console.ReadLine()?.Trim('"', ' ');

        if (string.IsNullOrEmpty(rootDirectory) || !Directory.Exists(rootDirectory))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Error: The specified folder does not exist. Please check the path and try again.");
            Console.ResetColor();
            Console.ReadLine();
            return;
        }

        try
        {
            string[] files = Directory.GetFiles(rootDirectory, "*.*", SearchOption.AllDirectories);
            int movedFilesCount = 0;

            foreach (string file in files)
            {
                FileInfo fileInfo = new FileInfo(file);

                if (fileInfo.DirectoryName.Equals(rootDirectory, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string destFileName = Path.Combine(rootDirectory, fileInfo.Name);

                if (File.Exists(destFileName))
                {
                    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileInfo.Name);
                    string extension = fileInfo.Extension;
                    int counter = 1;

                    while (File.Exists(destFileName))
                    {
                        destFileName = Path.Combine(rootDirectory, $"{nameWithoutExt}_{counter}{extension}");
                        counter++;
                    }
                }

                File.Move(file, destFileName);
                Console.WriteLine($"Moved: {fileInfo.Name}");
                movedFilesCount++;
            }

            string[] subDirectories = Directory.GetDirectories(rootDirectory);
            int deletedFoldersCount = 0;

            foreach (string subDir in subDirectories)
            {
                Directory.Delete(subDir, true);
                Console.WriteLine($"Deleted folder: {subDir}");
                deletedFoldersCount++;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== Operation completed successfully! ===");
            Console.WriteLine($"Files moved: {movedFilesCount}");
            Console.WriteLine($"Subfolders deleted: {deletedFoldersCount}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nAn error occurred during the process: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPress Enter to exit the program...");
        Console.ReadLine();
    }
}