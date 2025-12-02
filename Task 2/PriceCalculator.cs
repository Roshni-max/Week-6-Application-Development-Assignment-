using System;

// Task 2.1: File containing method that accepts delegate strategy
// and returns the final payable amount

namespace Task2
{
    public class PriceCalculator
    {
        // This method accepts the original price and a delegate
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            // Delegate decides which discount method will run
            return strategy(originalPrice);
        }
    }
}
