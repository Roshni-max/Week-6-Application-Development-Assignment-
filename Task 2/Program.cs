using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Task 2: Custom Delegate Results =====");

            // --------------------------
            // Using Calculate delegate
            // --------------------------
            Calculate calc;

            calc = CalculateDelegates.Add;
            Console.WriteLine($"Addition (10 + 5): {calc(10, 5)}");

            calc = CalculateDelegates.Subtract;
            Console.WriteLine($"Subtraction (10 - 5): {calc(10, 5)}");



            Console.WriteLine("\n===== Task 2.1: Discount Strategy Results =====");

            double originalPrice = 1000;

            // Festival Discount (20%)
            Console.WriteLine($"Festival Discount Price: Rs. {PriceCalculator.CalculateFinalPrice(originalPrice, DiscountStrategies.FestivalDiscount)}");

            // Seasonal Discount (10%)
            Console.WriteLine($"Seasonal Discount Price: Rs. {PriceCalculator.CalculateFinalPrice(originalPrice, DiscountStrategies.SeasonalDiscount)}");

            // No Discount (0%)
            Console.WriteLine($"No Discount Price: Rs. {PriceCalculator.CalculateFinalPrice(originalPrice, DiscountStrategies.NoDiscount)}");



            // -------------------------------
            // Lambda Expression → 30% Discount
            // -------------------------------
            double lambdaPrice = PriceCalculator.CalculateFinalPrice(originalPrice, p => p - (p * 0.30));
            Console.WriteLine($"\nLambda Discount (30% OFF): Rs. {lambdaPrice}");

            Console.ReadLine();
        }
    }
}

