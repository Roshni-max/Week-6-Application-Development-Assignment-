using System;

// Task 2: File for DiscountStrategy delegate and all discount methods

namespace Task2
{
    // Delegate that takes a price (double) and returns discounted price
    public delegate double DiscountStrategy(double price);

    public class DiscountStrategies
    {
        // Festival Discount → 20% OFF
        public static double FestivalDiscount(double price)
        {
            return price - (price * 0.20);
        }

        // Seasonal Discount → 10% OFF
        public static double SeasonalDiscount(double price)
        {
            return price - (price * 0.10);
        }

        // No Discount → return original price
        public static double NoDiscount(double price)
        {
            return price;
        }
    }
}
