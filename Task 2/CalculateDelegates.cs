using System;

// Task 2: File for Calculate delegate and Add/Subtract methods

namespace Task2
{
    // Delegate that accepts two integers and returns an integer
    public delegate int Calculate(int a, int b);

    public class CalculateDelegates
    {
        // Method for addition
        public static int Add(int x, int y)
        {
            return x + y;
        }

        // Method for subtraction
        public static int Subtract(int x, int y)
        {
            return x - y;
        }
    }
}
