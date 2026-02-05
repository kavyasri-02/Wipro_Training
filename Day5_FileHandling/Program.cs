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
            // File path (default directory)
            string filePath = "demo.txt";

            // Creating the file
            using (FileStream fs = File.Create(filePath))
            {
                // File created successfully
            }
            if (File.Exists(filePath))
            {
                Console.WriteLine("File created successfully: " + filePath);
            }

            // Writing data to the file using StreamWriter
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Hello, this is a demo file created today.");
                sw.WriteLine("This file is created to demonstrate file handling in C#.");
            }

            Console.WriteLine("Data written to file successfully.");

            Console.ReadLine(); // To keep console open
        }
    }
}