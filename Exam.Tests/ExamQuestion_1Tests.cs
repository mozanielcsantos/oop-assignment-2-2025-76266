using Xunit;
using oop_assignment_2_2025_76266;

namespace Exam.Tests
{
    public class ExamQuestion_1Tests
    {
        // ===== QUESTION 1A TESTS =====
        [Theory]
        [InlineData("0831234567")]
        [InlineData("0859876543")]
        [InlineData("0891122334")]
        [InlineData("0839999999")]
        [InlineData("0850000000")]
        [InlineData("0891234567")]
        public void IsValidIrishMobile_ValidNumbers_ReturnsTrue(string phone)
        {
            bool result = ExamQuestion_1.IsValidIrishMobile(phone);
            Assert.True(result, $"Expected {phone} to be valid");
        }

        [Theory]
        [InlineData("0812345678")]
        [InlineData("083 1234567")]
        [InlineData("08312345678")]
        [InlineData("083123456")]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("083-123-4567")]
        [InlineData(" 0831234567")]
        [InlineData("0831234567 ")]
        public void IsValidIrishMobile_InvalidNumbers_ReturnsFalse(string phone)
        {
            bool result = ExamQuestion_1.IsValidIrishMobile(phone);
            Assert.False(result, $"Expected {phone} to be invalid");
        }

        [Fact]
        public void IsValidIrishMobile_AssignmentExamples_MatchExpected()
        {
            // Expected Matches from assignment
            Assert.True(ExamQuestion_1.IsValidIrishMobile("0831234567"));
            Assert.True(ExamQuestion_1.IsValidIrishMobile("0899988776"));

            // Expected Non-Matches from assignment  
            Assert.False(ExamQuestion_1.IsValidIrishMobile("0812345678"));
            Assert.False(ExamQuestion_1.IsValidIrishMobile("083 1234567"));
            Assert.False(ExamQuestion_1.IsValidIrishMobile("08312345678"));
        }

        // ===== QUESTION 1B TESTS =====
        [Theory]
        [InlineData("Gold", 0.30)]
        [InlineData("GOLD", 0.30)]
        [InlineData("gold", 0.30)]
        [InlineData("Silver", 0.20)]
        [InlineData("SILVER", 0.20)]
        [InlineData("silver", 0.20)]
        [InlineData("Bronze", 0.10)]
        [InlineData("BRONZE", 0.10)]
        [InlineData("bronze", 0.10)]
        [InlineData("None", 0.00)]
        [InlineData("NONE", 0.00)]
        [InlineData("none", 0.00)]
        public void GetDiscount_ValidMembershipLevels_ReturnsCorrectDiscount(string level, decimal expected)
        {
            decimal result = ExamQuestion_1.GetDiscount(level);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Invalid")]
        [InlineData("Platinum")]
        [InlineData("Diamond")]
        [InlineData("Elite")]
        [InlineData("VIP")]
        [InlineData("Basic")]
        [InlineData("123")]
        [InlineData("GoldSilver")]
        public void GetDiscount_InvalidMembershipLevels_ReturnsZero(string level)
        {
            decimal result = ExamQuestion_1.GetDiscount(level);
            Assert.Equal(0.00m, result);
        }

        [Fact]
        public void GetDiscount_NullInput_ReturnsZero()
        {
            // FIXED: Added ! after null to handle nullable reference types
            decimal result = ExamQuestion_1.GetDiscount(null!);
            Assert.Equal(0.00m, result);
        }

        [Fact]
        public void GetDiscount_WithSpaces_TrimsAndReturnsCorrectValue()
        {
            Assert.Equal(0.30m, ExamQuestion_1.GetDiscount(" Gold "));
            Assert.Equal(0.20m, ExamQuestion_1.GetDiscount(" Silver "));
            Assert.Equal(0.10m, ExamQuestion_1.GetDiscount(" Bronze "));
        }

        [Fact]
        public void GetDiscount_OriginalExampleFromLink_ReturnsZeroForUnknown()
        {
            // These levels were in the original nested-if code but not in our refactored version
            Assert.Equal(0.00m, ExamQuestion_1.GetDiscount("Platinum"));
            Assert.Equal(0.00m, ExamQuestion_1.GetDiscount("Diamond"));
            Assert.Equal(0.00m, ExamQuestion_1.GetDiscount("Elite"));
            Assert.Equal(0.00m, ExamQuestion_1.GetDiscount("VIP"));
        }
    }
}