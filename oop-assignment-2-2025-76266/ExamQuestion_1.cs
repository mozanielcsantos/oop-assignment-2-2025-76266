using System;
using System.Text.RegularExpressions;

namespace oop_assignment_2_2025_76266
{
    public class ExamQuestion_1
    {
        public static void Run()
        {
            Console.WriteLine("=== Question 1.A (Regex) ===");

            // Test numbers from the assignment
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

            Console.WriteLine();
        }

        // This method MUST be public so tests can access it
        public static bool IsValidIrishMobile(string phone)
        {
            // Regex pattern explanation:
            // ^        = start of string
            // (083|085|089) = must start with 083, 085, or 089
            // \d{7}    = exactly 7 more digits (total 10 digits)
            // $        = end of string
            string pattern = @"^(083|085|089)\d{7}$";

            return Regex.IsMatch(phone, pattern);
        }
    }
}