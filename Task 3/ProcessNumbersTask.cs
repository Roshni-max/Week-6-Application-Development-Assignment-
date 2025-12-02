using System;

namespace Task_3  // <-- final correct namespace
{
    public class ProcessNumbersTask
    {
        // Method that accepts array + Func<int, bool>
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int num in numbers)
            {
                if (condition(num))
                {
                    Console.WriteLine(num);
                }
            }
        }
    }
}
