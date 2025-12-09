using Xunit;
using oop_assignment_2_2025_76266;

namespace Exam.Tests
{
    public class ExamQuestion_4Tests
    {
        // ===== QUESTION 4A TESTS =====
        [Theory]
        [InlineData(42, "00042")]
        [InlineData(0, "00000")]
        [InlineData(1, "00001")]
        [InlineData(123, "00123")]
        [InlineData(9999, "09999")]
        [InlineData(99999, "99999")]
        [InlineData(100000, "100000")] // More than 5 digits
        [InlineData(-42, "-00042")] // Negative
        [InlineData(-1, "-00001")]
        [InlineData(-99999, "-99999")]
        public void FormatToFiveDigits_VariousNumbers_ReturnsFiveDigits(int input, string expected)
        {
            // Act
            string result = ExamQuestion_4.FormatToFiveDigits(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FormatToFiveDigits_AssignmentExample_WorksCorrectly()
        {
            // Assignment example: Input 42 → Output 00042
            string result = ExamQuestion_4.FormatToFiveDigits(42);
            Assert.Equal("00042", result);
        }

        [Fact]
        public void FormatToFiveDigits_MinAndMaxValues()
        {
            // Test edge cases
            Assert.Equal("00000", ExamQuestion_4.FormatToFiveDigits(0));
            Assert.Equal("-00001", ExamQuestion_4.FormatToFiveDigits(-1));
            Assert.Equal("2147483647", ExamQuestion_4.FormatToFiveDigits(int.MaxValue));
            Assert.Equal("-2147483648", ExamQuestion_4.FormatToFiveDigits(int.MinValue));
        }

        [Fact]
        public void FormatToFiveDigits_AlwaysReturnsAtLeastFiveDigits()
        {
            // All results should be at least 5 characters long
            Assert.Equal(5, ExamQuestion_4.FormatToFiveDigits(0).Length);
            Assert.Equal(5, ExamQuestion_4.FormatToFiveDigits(1).Length);
            Assert.Equal(5, ExamQuestion_4.FormatToFiveDigits(9).Length);
            Assert.Equal(6, ExamQuestion_4.FormatToFiveDigits(100000).Length); // More than 5
            Assert.Equal(6, ExamQuestion_4.FormatToFiveDigits(-1).Length); // Negative sign + 5 digits
        }

        // ===== QUESTION 4B TESTS =====
        [Theory]
        [InlineData(1234.5, "€1,234.50")]
        [InlineData(42, "€42.00")]
        [InlineData(0, "€0.00")]
        [InlineData(0.99, "€0.99")]
        [InlineData(999999.99, "€999,999.99")]
        [InlineData(1000, "€1,000.00")]
        [InlineData(1234567.89, "€1,234,567.89")]
        [InlineData(-1234.5, "-€1,234.50")]
        [InlineData(-0.01, "-€0.01")]
        public void FormatPrice_VariousAmounts_ReturnsFormattedPrice(decimal input, string expected)
        {
            // Act
            string result = ExamQuestion_4.FormatPrice(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FormatPrice_AssignmentExample_WorksCorrectly()
        {
            // Assignment example: Input 1234.5 → Output €1,234.50
            string result = ExamQuestion_4.FormatPrice(1234.5m);
            Assert.Equal("€1,234.50", result);
        }

        [Fact]
        public void FormatPrice_AlwaysHasTwoDecimalPlaces()
        {
            // Test that all prices have exactly 2 decimal places
            Assert.EndsWith(".00", ExamQuestion_4.FormatPrice(42m));
            Assert.EndsWith(".50", ExamQuestion_4.FormatPrice(1234.5m));
            Assert.EndsWith(".99", ExamQuestion_4.FormatPrice(0.99m));
            Assert.EndsWith(".00", ExamQuestion_4.FormatPrice(1000m));
            Assert.EndsWith(".00", ExamQuestion_4.FormatPrice(0m));
        }

        [Fact]
        public void FormatPrice_IncludesEuroSymbol()
        {
            // All formatted prices should start with €
            Assert.StartsWith("€", ExamQuestion_4.FormatPrice(42m));
            Assert.StartsWith("€", ExamQuestion_4.FormatPrice(0m));
            Assert.StartsWith("€", ExamQuestion_4.FormatPrice(1234.5m));
            Assert.StartsWith("-€", ExamQuestion_4.FormatPrice(-42m)); // Negative
        }

        [Fact]
        public void FormatPrice_IncludesThousandsSeparators()
        {
            // Test thousands separators
            string result1 = ExamQuestion_4.FormatPrice(1000m);
            Assert.Contains(",", result1); // Should have comma for 1,000

            string result2 = ExamQuestion_4.FormatPrice(1234567.89m);
            Assert.Contains(",", result2); // Should have commas for 1,234,567.89

            string result3 = ExamQuestion_4.FormatPrice(999m);
            Assert.DoesNotContain(",", result3); // Should NOT have comma for 999
        }

        [Theory]
        [InlineData(1234.5678, "€1,234.57")] // Rounding test
        [InlineData(1234.5649, "€1,234.56")]
        [InlineData(1234.555, "€1,234.56")]
        [InlineData(1234.554, "€1,234.55")]
        public void FormatPrice_RoundsToTwoDecimalPlaces(decimal input, string expected)
        {
            // Act
            string result = ExamQuestion_4.FormatPrice(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FormatPrice_ExtremeValues()
        {
            // Test very large and very small values
            Assert.Equal("€9,999,999,999.99", ExamQuestion_4.FormatPrice(9999999999.99m));
            Assert.Equal("€0.01", ExamQuestion_4.FormatPrice(0.01m));
            Assert.Equal("-€9,999,999,999.99", ExamQuestion_4.FormatPrice(-9999999999.99m));
        }

        [Fact]
        public void FormatPrice_ManualMethod_ProducesSameResult()
        {
            // Test that both methods produce the same result
            decimal price = 1234.5m;
            string result1 = ExamQuestion_4.FormatPrice(price);
            string result2 = ExamQuestion_4.FormatPriceManual(price);

            Assert.Equal(result1, result2);
            Assert.Equal("€1,234.50", result1);
        }
    }
}
