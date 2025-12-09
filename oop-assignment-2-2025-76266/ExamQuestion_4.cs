using System;
using System.Globalization;

namespace oop_assignment_2_2025_76266
{
    public class ExamQuestion_4
    {
        public static void Run()
        {
            Console.WriteLine("=== Question 4.A (5-Digit Format) ===");
            TestFiveDigitFormat();

            Console.WriteLine("\n=== Question 4.B (Price Format) ===");
            TestPriceFormat();
        }

        // ===== QUESTION 4A =====
        // Format integer to always show 5 digits with leading zeros
        public static string FormatToFiveDigits(int number)
        {
            return number.ToString("D5");
        }

        // ===== QUESTION 4B =====
        // Format price with € symbol, thousands separators, and 2 decimal places
        public static string FormatPrice(decimal price)
        {
            // Create a custom number format
            return price.ToString("C", CultureInfo.CreateSpecificCulture("en-IE"));
        }

        // Alternative method using string formatting
        public static string FormatPriceManual(decimal price)
        {
            return string.Format(CultureInfo.CreateSpecificCulture("en-IE"), "€{0:N2}", price);
        }

        // ===== TEST METHODS =====
        private static void TestFiveDigitFormat()
        {
            Console.WriteLine("Testing 5-Digit Number Format:");
            Console.WriteLine("------------------------------");

            var testCases = new (int Input, string Expected)[]
            {
                (42, "00042"),
                (0, "00000"),
                (123, "00123"),
                (99999, "99999"),
                (1, "00001"),
                (123456, "123456"), // More than 5 digits
                (-42, "-00042"), // Negative numbers
                (-1, "-00001")
            };

            foreach (var test in testCases)
            {
                string result = FormatToFiveDigits(test.Input);
                string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"Input: {test.Input,6} → Output: {result} ({status})");
            }
        }

        private static void TestPriceFormat()
        {
            Console.WriteLine("Testing Price Format:");
            Console.WriteLine("---------------------");

            var testCases = new (decimal Input, string Expected)[]
            {
                (1234.5m, "€1,234.50"),
                (42m, "€42.00"),
                (0m, "€0.00"),
                (999999.99m, "€999,999.99"),
                (1234567.89m, "€1,234,567.89"),
                (0.99m, "€0.99"),
                (1000m, "€1,000.00"),
                (-1234.5m, "-€1,234.50") // Negative price
            };

            foreach (var test in testCases)
            {
                string result = FormatPrice(test.Input);
                string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"Input: {test.Input,12:F2} → Output: {result} ({status})");
            }
        }
    }
}