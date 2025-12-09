using Xunit;
using oop_assignment_2_2025_76266;
using System.Collections.Generic;

namespace Exam.Tests
{
    public class ExamQuestion_3Tests
    {
        [Fact]
        public void CalculateAverageRating_WithRatings_ReturnsCorrectAverage()
        {
            var ratings = new List<int> { 5, 4, 4, 5, 3 };
            double result = ExamQuestion_3.CalculateAverageRating(ratings);
            Assert.Equal(4.2, result, 1);
        }

        [Theory]
        [InlineData(new int[] { 4, 3, 5 }, 4.0)]
        [InlineData(new int[] { 5, 5, 5, 4 }, 4.75)]
        [InlineData(new int[] { 3, 3, 4 }, 3.333)]
        [InlineData(new int[] { 5 }, 5.0)]
        [InlineData(new int[] { 1, 1, 1, 1, 1 }, 1.0)]
        public void CalculateAverageRating_VariousRatings_ReturnsCorrectAverage(int[] ratingArray, double expected)
        {
            var ratings = new List<int>(ratingArray);
            double result = ExamQuestion_3.CalculateAverageRating(ratings);
            Assert.Equal(expected, result, 2);
        }

        [Fact]
        public void CalculateAverageRating_EmptyList_ReturnsZero()
        {
            var ratings = new List<int>();
            double result = ExamQuestion_3.CalculateAverageRating(ratings);
            Assert.Equal(0.0, result);
        }

        [Fact]
        public void CalculateAverageRating_NullList_ReturnsZero()
        {
            double result = ExamQuestion_3.CalculateAverageRating(null!); // FIXED: Added !
            Assert.Equal(0.0, result);
        }

        [Fact]
        public void GetTopRatedProduct_ReturnsCorrectTopProduct()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 })
            };

            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("Keyboard", topProduct.Name);
            Assert.Equal(4.75, topProduct.AverageRating);
        }

        [Fact]
        public void GetTopRatedProduct_WithEmptyRatings_IgnoresEmptyProducts()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4 }),
                ("Headphones", new List<int> { }),
                ("Keyboard", new List<int> { 5, 5 }),
                ("Monitor", new List<int> { })
            };

            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("Keyboard", topProduct.Name);
            Assert.Equal(5.0, topProduct.AverageRating);
        }

        [Fact]
        public void GetTopRatedProduct_AllEmptyRatings_ReturnsEmptyResult()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { }),
                ("Headphones", new List<int> { }),
                ("Keyboard", new List<int> { })
            };

            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("", topProduct.Name);
            Assert.Equal(0.0, topProduct.AverageRating);
        }

        [Fact]
        public void GetTopRatedProduct_EmptyProductList_ReturnsEmptyResult()
        {
            var products = new List<(string Name, List<int> Ratings)>();
            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("", topProduct.Name);
            Assert.Equal(0.0, topProduct.AverageRating);
        }

        [Fact]
        public void GetTopRatedProduct_NullProductList_ReturnsEmptyResult()
        {
            var topProduct = ExamQuestion_3.GetTopRatedProduct(null!); // FIXED: Added !
            Assert.Equal("", topProduct.Name);
            Assert.Equal(0.0, topProduct.AverageRating);
        }

        [Fact]
        public void GetTopRatedProduct_TieInRatings_ReturnsFirstWithHighestRating()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("ProductA", new List<int> { 5, 5 }),
                ("ProductB", new List<int> { 5, 5 }),
                ("ProductC", new List<int> { 4, 4 })
            };

            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("ProductA", topProduct.Name);
            Assert.Equal(5.0, topProduct.AverageRating);
        }

        [Fact]
        public void AssignmentExample_ProducesCorrectResults()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 })
            };

            Assert.Equal(4.2, ExamQuestion_3.CalculateAverageRating(products[0].Ratings), 1);
            Assert.Equal(4.0, ExamQuestion_3.CalculateAverageRating(products[1].Ratings), 1);
            Assert.Equal(4.75, ExamQuestion_3.CalculateAverageRating(products[2].Ratings), 2);
            Assert.Equal(3.333, ExamQuestion_3.CalculateAverageRating(products[3].Ratings), 3);

            var topProduct = ExamQuestion_3.GetTopRatedProduct(products);
            Assert.Equal("Keyboard", topProduct.Name);
            Assert.Equal(4.75, topProduct.AverageRating, 2);
        }

        [Fact]
        public void TestEmptyRatingList_ReturnsNoRatingsAvailable()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("TestProduct", new List<int> { })
            };

            double average = ExamQuestion_3.CalculateAverageRating(products[0].Ratings);
            Assert.Equal(0.0, average);
        }
    }
}
