using System;
using System.Collections.Generic;
using System.Linq;
using Task_5.Models;

namespace Task_5.Task5Solutions
{
    public static class LinqContinuedTasks
    {
        // ============================================================
        // 1. AGGREGATION OPERATORS
        // ============================================================
        public static void AggregationOperators()
        {
            Console.WriteLine("=== Aggregation Operators ===");

            // Creating sample cashier sales list
            List<CashierSales> salesData = new List<CashierSales>
            {
                new CashierSales { CashierName = "Ram",    SalesAmount = 15000 },
                new CashierSales { CashierName = "Sita",   SalesAmount = 12000 },
                new CashierSales { CashierName = "Hari",   SalesAmount = 18000 },
                new CashierSales { CashierName = "Gita",   SalesAmount = 9000 }
            };

            // Total number of cashiers
            int totalCashiers = salesData.Count();

            // Total sales
            double totalSales = salesData.Sum(c => c.SalesAmount);

            // Highest sale
            double highestSale = salesData.Max(c => c.SalesAmount);

            // Lowest sale
            double lowestSale = salesData.Min(c => c.SalesAmount);

            // Average sale
            double averageSale = salesData.Average(c => c.SalesAmount);

            // Displaying results
            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales of the Day: Rs. {totalSales}");
            Console.WriteLine($"Highest Sale: Rs. {highestSale}");
            Console.WriteLine($"Lowest Sale: Rs. {lowestSale}");
            Console.WriteLine($"Average Sale: Rs. {averageSale:F2}");

            Console.WriteLine("-----------------------------------------\n");
        }

        // ============================================================
        // 2. QUANTIFIER OPERATORS (Any / All)
        // ============================================================
        public static void QuantifierOperators()
        {
            Console.WriteLine("=== Quantifier Operators (Any / All) ===");

            // Creating sample list of applicants
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Rohan", Age = 17 },
                new Applicant { Name = "Aarav", Age = 19 },
                new Applicant { Name = "Sita", Age = 22 },
                new Applicant { Name = "Mina", Age = 16 }
            };

            // Check if any applicant is under 18
            bool anyUnder18 = applicants.Any(a => a.Age < 18);

            // Check if all applicants are above 16
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Any applicant under 18? : {anyUnder18}");
            Console.WriteLine($"Are all applicants above 16? : {allAbove16}");

            Console.WriteLine("-----------------------------------------\n");
        }

        // ============================================================
        // 3. ELEMENT OPERATORS (First, Last, FirstOrDefault)
        // ============================================================
        public static void ElementOperators()
        {
            Console.WriteLine("=== Element Operators (First/Last/FirstOrDefault) ===");

            // Creating sample list of music objects
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Intro Theme", DurationSeconds = 120 },
                new Music { Title = "Rock Anthem", DurationSeconds = 300 },
                new Music { Title = "Soft Melody", DurationSeconds = 260 },
                new Music { Title = "Epic Finale", DurationSeconds = 700 }
            };

            // First song
            var firstSong = songs.First();

            // Last song
            var lastSong = songs.Last();

            // First song with duration above 4 minutes (240 seconds)
            var songAbove4Min = songs.FirstOrDefault(s => s.DurationSeconds > 240);

            // Safe result for song longer than 10 minutes (600 seconds) using FirstOrDefault
            var longSong = songs.FirstOrDefault(s => s.DurationSeconds > 600);

            Console.WriteLine($"First Song: {firstSong.Title}");
            Console.WriteLine($"Last Song: {lastSong.Title}");

            Console.WriteLine(songAbove4Min != null
                ? $"First song above 4 minutes: {songAbove4Min.Title}"
                : "No song found above 4 minutes");

            Console.WriteLine(longSong != null
                ? $"Song longer than 10 minutes: {longSong.Title}"
                : "No song longer than 10 minutes found (safe result)");

            Console.WriteLine("-----------------------------------------\n");
        }
    }
}
