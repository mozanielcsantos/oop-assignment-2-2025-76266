using System;
using System.Collections.Generic;
using System.Linq;

namespace oop_assignment_2_2025_76266
{
    public class ExamQuestion_3
    {
        public static void Run()
        {
            Console.WriteLine("=== Question 3 (Product Ratings) ===");
            AnalyzeProductRatings();
        }

        public static void AnalyzeProductRatings()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 }),
                ("Monitor", new List<int> { })
            };

            Console.WriteLine("Product Rating Analysis:");
            Console.WriteLine("========================");

            var productResults = new List<(string Name, double AverageRating, bool HasRatings)>();

            foreach (var product in products)
            {
                double averageRating = CalculateAverageRating(product.Ratings);
                productResults.Add((product.Name, averageRating, product.Ratings.Any()));

                if (product.Ratings.Any())
                {
                    Console.WriteLine($"{product.Name}: Average Rating = {averageRating:F1}");
                }
                else
                {
                    Console.WriteLine($"{product.Name}: No ratings available");
                }
            }

            Console.WriteLine();

            var productsWithRatings = productResults.Where(p => p.HasRatings).ToList();

            if (productsWithRatings.Any())
            {
                var topProduct = productsWithRatings.OrderByDescending(p => p.AverageRating).First();
                Console.WriteLine($"The top-rated product is {topProduct.Name} with an average rating of {topProduct.AverageRating:F1}");
            }
            else
            {
                Console.WriteLine("No products have ratings.");
            }
        }

        public static double CalculateAverageRating(List<int> ratings)
        {
            if (ratings == null || ratings.Count == 0)
            {
                return 0.0;
            }

            return ratings.Average();
        }

        public static (string Name, double AverageRating) GetTopRatedProduct(List<(string Name, List<int> Ratings)> products)
        {
            if (products == null || !products.Any())
            {
                return ("", 0.0);
            }

            var productsWithRatings = products
                .Where(p => p.Ratings != null && p.Ratings.Any())
                .Select(p => (p.Name, AverageRating: p.Ratings.Average()))
                .ToList();

            if (!productsWithRatings.Any())
            {
                return ("", 0.0);
            }

            return productsWithRatings.OrderByDescending(p => p.AverageRating).First();
        }
    }
}