using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Enter path for copy file: ");
        string startPath = Console.ReadLine();

        Console.Write("enter final path for file: ");
        string finalPath = Console.ReadLine();

        File.Copy(startPath, finalPath, true);

        Console.WriteLine("File was copy.");
    }
}