using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5_FileHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Firstdemo.txt";

            // Create and Write to file
            using (FileStream fs = File.Create(filePath))
            {
                // File created
            }

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Hello, this is a demo file created today.");
                sw.WriteLine("This file is created to demonstrate file handling in C#.");
            }

            Console.WriteLine("File created and written successfully.");

            // Read file
            using (StreamReader sr = new StreamReader(filePath))
            {
                string content = sr.ReadToEnd();
                Console.WriteLine("\nFile Content:");
                Console.WriteLine(content);
            }

            // Delete file using ONLY if block
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("\nFile deleted successfully.");
            }

            Console.ReadLine();
        }
    }
}
