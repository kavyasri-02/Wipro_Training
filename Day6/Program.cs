using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating a non-generic Stack
            Stack stack = new Stack();

            // Pushing elements into the stack
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            Console.WriteLine("Elements pushed into stack.");

            // Pop operation
            object poppedValue = stack.Pop();
            Console.WriteLine("Popped Value: " + poppedValue);

            // Peek operation
            object topValue = stack.Peek();
            Console.WriteLine("Top Value: " + topValue);

            // Check if stack contains an element
            bool contains20 = stack.Contains(20);
            Console.WriteLine("Stack contains 20: " + contains20);

            // Count of elements
            Console.WriteLine("Current Count: " + stack.Count);

            // Display stack elements
            Console.WriteLine("Stack elements:");
            foreach (object item in stack)
            {
                Console.WriteLine(item);
            }

            // Clear stack
            stack.Clear();
            Console.WriteLine("Stack cleared. Count after clearing: " + stack.Count);

            Console.ReadLine();
        }
    }
}