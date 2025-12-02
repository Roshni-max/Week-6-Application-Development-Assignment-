using System;
using System.Collections.Generic;
using Task6.Models;
using Task6.Services;

namespace Task6
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample list of bookings created for testing LINQ operations
            List<Booking> bookingList = new List<Booking>()
            {
                new Booking { CustomerName = "Aarav", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new Booking { CustomerName = "Sita", Destination = "Dubai", Price = 45000, DurationInDay = 6, IsInternational = true },
                new Booking { CustomerName = "Rohan", Destination = "Kathmandu", Price = 12000, DurationInDay = 5, IsInternational = false },
                new Booking { CustomerName = "John", Destination = "Thailand", Price = 38000, DurationInDay = 7, IsInternational = true },
                new Booking { CustomerName = "Mina", Destination = "Chitwan", Price = 15000, DurationInDay = 4, IsInternational = false }
            };

            // Creating processor to handle LINQ logic
            BookingProcessor processor = new BookingProcessor();

            // Processing and displaying results
            processor.ProcessBookings(bookingList);

            Console.ReadLine();
        }
    }
}
