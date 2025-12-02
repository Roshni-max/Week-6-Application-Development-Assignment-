using System;
using System.Collections.Generic;
using System.Linq;
using Task_4.Models;

namespace Task_4.Task4Solutions
{
    public static class LinqTasks
    {
        // ---------------------------------------------------------
        // 1. SELECT / PROJECTION
        // ---------------------------------------------------------
        public static void SelectAndProject()
        {
            Console.WriteLine("=== Selecting / Projection ===");

            // Creating a list of integers as instructed.
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Using LINQ Select() to square each number.
            var squaredNumbers = numbers.Select(n => n * n);

            // Printing squared numbers.
            Console.WriteLine("Squared Numbers: ");
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine("---------------------------------------\n");
        }

        // ---------------------------------------------------------
        // 2. FILTERING (Where)
        // ---------------------------------------------------------
        public static void FilterPremiumBooks()
        {
            Console.WriteLine("=== Filtering Books (Where) ===");

            // Creating a list of sample books.
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# in Depth", Price = 1500 },
                new Book { Title = "Learn SQL", Price = 900 },
                new Book { Title = "LINQ Mastery", Price = 1200 },
                new Book { Title = "Basic HTML", Price = 500 }
            };

            // LINQ Where: filtering books priced above Rs. 1000.
            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Books priced above Rs. 1000:");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            Console.WriteLine("---------------------------------------\n");
        }

        // ---------------------------------------------------------
        // 3. SORTING (OrderBy)
        // ---------------------------------------------------------
        public static void SortStudents()
        {
            Console.WriteLine("=== Sorting Students Alphabetically ===");

            // Sample list of students.
            List<Student> students = new List<Student>
            {
                new Student { Name = "Sujan" },
                new Student { Name = "Aarav" },
                new Student { Name = "Kritika" },
                new Student { Name = "Manish" },
                new Student { Name = "Bishal" },
                new Student { Name = "Sandesh" },
                new Student { Name = "Rina" },
                new Student { Name = "Nischal" },
                new Student { Name = "Prakash" },
                new Student { Name = "Deepa" }
            };

            // Sorting alphabetically using OrderBy().
            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Sorted Student Names:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }

            Console.WriteLine("---------------------------------------\n");
        }
    }
}
