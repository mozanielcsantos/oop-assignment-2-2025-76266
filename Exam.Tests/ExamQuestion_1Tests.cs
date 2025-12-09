using Xunit;
using oop_assignment_2_2025_76266;

namespace Exam.Tests
{
    public class ExamQuestion_1Tests
    {
        // Test VALID numbers (should return true)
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

        // Test INVALID numbers (should return false)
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

        // Test specific examples from assignment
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
    }
}