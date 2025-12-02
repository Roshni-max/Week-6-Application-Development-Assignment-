using System;
using System.Collections.Generic;
using System.Linq;
using Task6.Models;

namespace Task6.Services
{
    // This class performs all the LINQ operations required in the task
    public class BookingProcessor
    {
        public void ProcessBookings(List<Booking> bookings)
        {
            // Step 1: Filtering based on price and duration
            var filteredList = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)
                .ToList();

            // Step 2: Transforming the filtered list into a new projection
            var transformedList = filteredList
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .ToList();

            // Step 3: Sorting by category first (Domestic first), then by price
            var sortedList = transformedList
                .OrderBy(b => b.Category)
                .ThenBy(b => b.Price)
                .ToList();

            // Step 4: Clean display output
            Console.WriteLine("\n===== Filtered & Sorted Tour Summary =====\n");

            foreach (var item in sortedList)
            {
                Console.WriteLine($"Customer: {item.CustomerName}");
                Console.WriteLine($"Destination: {item.Destination}");
                Console.WriteLine($"Category: {item.Category}");
                Console.WriteLine($"Price: Rs. {item.Price}");
                Console.WriteLine("---------------------------------------------");
            }
        }
    }
}
