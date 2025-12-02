using System;

namespace Task6.Models
{
    // Model class to represent a tour booking record
    public class Booking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }
}
