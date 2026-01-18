using System.IO;
namespace Lesson12
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Write path");
            string path = Console.ReadLine();
            if (Directory.Exists(path))
            {
                FileManeger fileManeger = new FileManeger(path);
                while (true)
                {
                    Console.Clear();
                    fileManeger.ReadNameOfAllDirectoriers();


                    Console.WriteLine(@"
1)Create file
2)Delite file
3)Create path
4)Delite path
5)Go to the previous directory
6)Go to the directory by index
7)Go to the directory
8)Exist");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    //fileManeger.ReadNameOfAllDirectoriers();
                    switch (choice)
                    {
                        case 1:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();
                            fileManeger.CreateFile();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 2:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();

                            fileManeger.DeliteFile();
                            Console.ReadKey();
                            Console.Clear();

                            break;
                        case 3:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();

                            fileManeger.CreateDirectory();
                            Console.ReadKey();
                            Console.Clear();
                            Console.Clear();

                            break;
                        case 4:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();
                            fileManeger.DeleteDirectory();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 5:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();
                            fileManeger.GoToPreviousDirectory();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 6:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();
                            fileManeger.GoToDirectoryByIndex();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 7:
                            Console.Clear();
                            fileManeger.ReadNameOfAllDirectoriers();
                            fileManeger.GoToDirectory();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 8:
                            Environment.Exit(0);
                            break;
                    }
                    
                }
            }
            else
            {
                Console.WriteLine("Error");
            }
            //FileManeger fileManeger = new FileManeger("C:\\Users\\Brain\\Desktop");

        }
    }
}