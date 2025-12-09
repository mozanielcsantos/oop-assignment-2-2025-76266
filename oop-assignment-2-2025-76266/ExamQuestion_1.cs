using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace oop_assignment_2_2025_76266
{
    public class ExamQuestion_1
    {
        public static void Run()
        {
            Console.WriteLine("=== Question 1.A (Regex) ===");

            string[] testNumbers = {
                "0831234567",
                "0859876543",
                "0891122334",
                "0812345678",
                "083 1234567",
                "08312345678"
            };

            Console.WriteLine("Testing Irish mobile numbers:");
            Console.WriteLine("-----------------------------");

            foreach (var num in testNumbers)
            {
                bool isValid = IsValidIrishMobile(num);
                string status = isValid ? "✓ VALID" : "✗ INVALID";
                Console.WriteLine($"{num.PadRight(15)} → {status}");
            }

            Console.WriteLine("\n=== Question 1.B (Discount Refactor) ===");
            TestDiscountCalculator();
        }

        public static bool IsValidIrishMobile(string phone)
        {
            string pattern = @"^(083|085|089)\d{7}$";
            return Regex.IsMatch(phone, pattern);
        }

        public static decimal GetDiscount(string membershipLevel)
        {
            // Handle null immediately
            if (membershipLevel == null)
            {
                return 0.00m;
            }

            var discountRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                {"Gold", 0.30m},
                {"Silver", 0.20m},
                {"Bronze", 0.10m},
                {"None", 0.00m}
            };

            string cleanedLevel = membershipLevel.Trim();

            if (discountRates.TryGetValue(cleanedLevel, out decimal discount))
            {
                return discount;
            }

            return 0.00m;
        }

        private static void TestDiscountCalculator()
        {
            Console.WriteLine("Testing Discount Calculator:");
            Console.WriteLine("----------------------------");

            var testCases = new (string Level, decimal ExpectedDiscount)[]
            {
                ("Gold", 0.30m),
                ("GOLD", 0.30m),
                ("gold", 0.30m),
                ("Silver", 0.20m),
                ("silver", 0.20m),
                ("Bronze", 0.10m),
                ("bronze", 0.10m),
                ("None", 0.00m),
                ("none", 0.00m),
                ("Invalid", 0.00m),
                ("", 0.00m),
                ("Platinum", 0.00m),
                ("Diamond", 0.00m),
                (" Gold ", 0.30m),
                (" Silver ", 0.20m)
            };

            foreach (var test in testCases)
            {
                decimal actualDiscount = GetDiscount(test.Level);
                string result = actualDiscount == test.ExpectedDiscount ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"Level: '{test.Level.PadRight(10)}' → Discount: {actualDiscount:P0} ({result})");
            }
        }
    }
}