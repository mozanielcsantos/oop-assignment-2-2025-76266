using Xunit;
using oop_assignment_2_2025_76266;

namespace Exam.Tests
{
    public class ExamQuestion_2Tests
    {
        // ===== QUESTION 2A TESTS =====
        [Theory]
        [InlineData(10, 2, "5")]
        [InlineData(0, 5, "0")]
        [InlineData(100, 10, "10")]
        [InlineData(7, 3, "2")]
        [InlineData(-10, 2, "-5")]
        [InlineData(10, -2, "-5")]
        public void Divide_ValidDivision_ReturnsResult(int numerator, int denominator, string expected)
        {
            string result = ExamQuestion_2.Divide(numerator, denominator);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(0, 0)]
        [InlineData(-5, 0)]
        [InlineData(100, 0)]
        public void Divide_ByZero_ReturnsErrorMessage(int numerator, int denominator)
        {
            string result = ExamQuestion_2.Divide(numerator, denominator);
            Assert.Equal("Cannot divide by zero.", result);
        }

        [Fact]
        public void Divide_AssignmentExample_WorksCorrectly()
        {
            string result = ExamQuestion_2.Divide(10, 0);
            Assert.Equal("Cannot divide by zero.", result);
        }

        // ===== QUESTION 2B TESTS =====
        [Theory]
        [InlineData("42", "42")]
        [InlineData("0", "0")]
        [InlineData("-42", "-42")]
        [InlineData("  123  ", "123")]
        [InlineData("2147483647", "2147483647")]
        [InlineData("-2147483648", "-2147483648")]
        public void ConvertToInt_ValidNumbers_ReturnsNumber(string input, string expected)
        {
            string result = ExamQuestion_2.ConvertToInt(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("")]
        [InlineData("123.45")]
        [InlineData("12a34")]
        [InlineData("12-34")]
        [InlineData("one")]
        public void ConvertToInt_InvalidFormat_ReturnsErrorMessage(string input)
        {
            string result = ExamQuestion_2.ConvertToInt(input);
            Assert.Equal("Invalid number entered.", result);
        }

        [Theory]
        [InlineData("9999999999")]
        [InlineData("-9999999999")]
        [InlineData("2147483648")]
        [InlineData("-2147483649")]
        public void ConvertToInt_Overflow_ReturnsErrorMessage(string input)
        {
            string result = ExamQuestion_2.ConvertToInt(input);
            Assert.Equal("Number is too large or too small.", result);
        }

        [Fact]
        public void ConvertToInt_AssignmentExample_WorksCorrectly()
        {
            string result = ExamQuestion_2.ConvertToInt("abc");
            Assert.Equal("Invalid number entered.", result);
        }

        // ===== QUESTION 2C TESTS =====
        [Theory]
        [InlineData(25, "Registration successful.")]
        [InlineData(18, "Registration successful.")]
        [InlineData(30, "Registration successful.")]
        [InlineData(100, "Registration successful.")]
        public void RegisterUser_ValidAge_ReturnsSuccessMessage(int age, string expected)
        {
            string result = ExamQuestion_2.RegisterUser(age);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(15)]
        [InlineData(0)]
        [InlineData(17)]
        [InlineData(-5)]
        [InlineData(1)]
        public void RegisterUser_InvalidAge_ReturnsErrorMessage(int age)
        {
            string result = ExamQuestion_2.RegisterUser(age);
            Assert.Equal("User must be at least 18 to register.", result);
        }

        [Fact]
        public void RegisterUser_AssignmentExamples_WorkCorrectly()
        {
            string validResult = ExamQuestion_2.RegisterUser(25);
            Assert.Equal("Registration successful.", validResult);

            string invalidResult = ExamQuestion_2.RegisterUser(15);
            Assert.Equal("User must be at least 18 to register.", invalidResult);
        }

        [Fact]
        public void RegisterUser_Exactly18_IsAllowed()
        {
            string result = ExamQuestion_2.RegisterUser(18);
            Assert.Equal("Registration successful.", result);
        }
    }
}