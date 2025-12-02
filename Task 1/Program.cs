using System;

class Program
{
    static void Main()
    {
        // Creating object of Rectangle class
        Rectangle rect = new Rectangle();

        // Assigning values to length and breadth
        rect.Length = 10;
        rect.Breadth = 5;

        // Displaying rectangle details
        Console.WriteLine(rect.ShowDetails());

        // Displaying area
        Console.WriteLine("Area: " + rect.GetArea());

        // Displaying perimeter
        Console.WriteLine("Perimeter: " + rect.GetPerimeter());
    }
}
