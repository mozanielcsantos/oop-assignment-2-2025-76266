using System;

namespace oop_assignment_2_2025_76266
{
    public class ExamQuestion_2
    {
        public static void Run()
        {
            Console.WriteLine("=== Question 2.A (Division) ===");
            TestDivision();

            Console.WriteLine("\n=== Question 2.B (Number Conversion) ===");
            TestNumberConversion();

            Console.WriteLine("\n=== Question 2.C (User Registration) ===");
            TestUserRegistration();
        }

        // ===== QUESTION 2A =====
        public static string Divide(int numerator, int denominator)
        {
            try
            {
                int result = numerator / denominator;
                return result.ToString();
            }
            catch (DivideByZeroException)
            {
                return "Cannot divide by zero.";
            }
        }

        // ===== QUESTION 2B =====
        public static string ConvertToInt(string input)
        {
            try
            {
                int number = int.Parse(input);
                return number.ToString();
            }
            catch (FormatException)
            {
                return "Invalid number entered.";
            }
            catch (OverflowException)
            {
                return "Number is too large or too small.";
            }
        }

        // ===== QUESTION 2C =====
        public static string RegisterUser(int age)
        {
            try
            {
                if (age < 18)
                {
                    throw new ArgumentOutOfRangeException(nameof(age), "Age must be at least 18.");
                }

                return "Registration successful.";
            }
            catch (ArgumentOutOfRangeException)
            {
                return "User must be at least 18 to register.";
            }
        }

        // ===== TEST METHODS =====
        private static void TestDivision()
        {
            Console.WriteLine("Testing Division:");
            Console.WriteLine("-----------------");

            var testCases = new (int Num, int Denom, string Expected)[]
            {
                (10, 2, "5"),
                (10, 0, "Cannot divide by zero."),
                (0, 5, "0"),
                (100, 10, "10"),
                (7, 3, "2")
            };

            foreach (var test in testCases)
            {
                string result = Divide(test.Num, test.Denom);
                string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"{test.Num} / {test.Denom} = {result} ({status})");
            }
        }

        private static void TestNumberConversion()
        {
            Console.WriteLine("Testing Number Conversion:");
            Console.WriteLine("--------------------------");

            var testCases = new (string Input, string Expected)[]
            {
                ("42", "42"),
                ("abc", "Invalid number entered."),
                ("123.45", "Invalid number entered."),
                ("", "Invalid number entered."),
                ("9999999999", "Number is too large or too small."),
                ("-42", "-42"),
                ("  123  ", "123")
            };

            foreach (var test in testCases)
            {
                string result = ConvertToInt(test.Input);
                string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"Input: '{test.Input}' → Output: {result} ({status})");
            }
        }

        private static void TestUserRegistration()
        {
            Console.WriteLine("Testing User Registration:");
            Console.WriteLine("--------------------------");

            var testCases = new (int Age, string Expected)[]
            {
                (25, "Registration successful."),
                (15, "User must be at least 18 to register."),
                (18, "Registration successful."),
                (0, "User must be at least 18 to register."),
                (100, "Registration successful."),
                (17, "User must be at least 18 to register.")
            };

            foreach (var test in testCases)
            {
                string result = RegisterUser(test.Age);
                string status = result == test.Expected ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"Age: {test.Age} → {result} ({status})");
            }
        }
    }
}