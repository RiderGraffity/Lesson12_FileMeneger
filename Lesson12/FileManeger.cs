using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lesson12
{
    internal class FileManeger
    {
        public string path { get; set; }

        public FileManeger(string path)
        {
            this.path = path;
        }


        public void ReadNameOfAllDirectoriers()
        {
            try
            {
                Console.WriteLine(this.path);

                string[] directories = Directory.GetDirectories(path);
                int count = 0;

                Console.WriteLine("{0,-5} | {1,-50} | {2,-10} | {3,-25}",
                    "№", "Directory name", "Type", "Datetime");
                Console.WriteLine(new string('-', 100));

                foreach (string dir in directories)
                {
                    string dirName = Path.GetFileName(dir);
                    DateTime creationTime = Directory.GetCreationTime(dir);

                    Console.WriteLine("{0,-5} | {1,-50} | {2,-10} | {3,-25}",
                        count++, dirName, "<DIR>", creationTime);
                }

                Console.WriteLine(new string('=', 100));

                string[] files = Directory.GetFiles(path);

                Console.WriteLine("{0,-5} | {1,-50} | {2,-10} | {3,-25}",
                    "№", "File name", "Type", "Datetime");
                Console.WriteLine(new string('-', 100));

                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string fileType = Path.GetExtension(file);
                    DateTime creationTime = File.GetCreationTime(file);

                    Console.WriteLine("{0,-5} | {1,-50} | {2,-10} | {3,-25}",
                        count++, fileName, fileType, creationTime);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Dont have access");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("No dirs");
            }
        }


        public void CreateFile()
        {
            Console.WriteLine(@"Write name of file with type
Example: newfile.txt");

            string fileName = Console.ReadLine();
            string filePath = Path.Combine(path, fileName);
            try
            {
                using (FileStream fs = File.Create(filePath))
                {
                    byte[] info = new UTF8Encoding(true).GetBytes("This is some text in the file.");
                    fs.Write(info, 0, info.Length);
                }
                Console.WriteLine("File created: " + filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }



        }


        public void DeliteFile()
        {
            Console.WriteLine(@"Wtite Name of file
Example new_file.txt");


            string fileName = Console.ReadLine();

            string filePath = Path.Combine(path, fileName);
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Console.WriteLine("File deleted: " + filePath);
                }
                else
                {
                    Console.WriteLine("File not found: " + filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        public void CreateDirectory()
        {
            Console.WriteLine("Write directory name:");
            string dirName = Console.ReadLine();

            string fullPath = Path.Combine(path, dirName);

            try
            {
                Directory.CreateDirectory(fullPath);
                Console.WriteLine($"Directory created: {fullPath}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Dont have access");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void DeleteDirectory()
        {
            Console.WriteLine("Write directory name to delete:");
            string dirName = Console.ReadLine();

            string fullPath = Path.Combine(path, dirName);

            try
            {
                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, true); 
                    Console.WriteLine($"Directory deleted: {fullPath}");
                }
                else
                {
                    Console.WriteLine("Directory not found");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Dont have access");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void GoToPreviousDirectory()
        {
            string parentDirectory = Directory.GetParent(path)?.FullName;
            if (parentDirectory != null)
            {
                path = parentDirectory;
                Console.WriteLine("Moved to previous directory: " + path);
            }
            else
            {
                Console.WriteLine("No previous directory.");
            }
        }

        public void GoToDirectoryByIndex()
        {

            Console.WriteLine("Write index");
            int index = Convert.ToInt32(Console.ReadLine());    
            string[] directories = Directory.GetDirectories(path);
            if (index >= 0 && index < directories.Length)
            {
                path = directories[index];
                Console.WriteLine("Moved to directory: " + path);
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }
        }


        public void GoToDirectory()
        {
            Console.WriteLine("Write directory name:");
            string dirName = Console.ReadLine();
            string newPath = Path.Combine(path, dirName);
            if (Directory.Exists(newPath))
            {
                path = newPath;
                Console.WriteLine("Moved to directory: " + path);
            }
            else
            {
                Console.WriteLine("Directory not found.");
            }
        }
    }
}
