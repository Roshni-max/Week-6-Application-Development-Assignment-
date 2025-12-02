using System;

namespace Task_3   // <-- must match exactly
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Task 3: Built-in Delegate (Func) =====");

            int[] numbers = { 3, 6, 9, 12, 15, 20 };

            // Print only even numbers
            Console.WriteLine("Even Numbers:");
            ProcessNumbersTask.ProcessNumbers(numbers, num => num % 2 == 0);

            // Print numbers greater than 10
            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbersTask.ProcessNumbers(numbers, num => num > 10);

            Console.ReadLine();
        }
    }
}
