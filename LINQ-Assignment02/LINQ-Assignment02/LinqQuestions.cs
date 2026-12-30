using System;
using System.Collections.Generic;
using System.Linq;
using LINQ.DataSources;
using LINQ.Models;

namespace LINQ_Assignment02
{
    public static class LinqQuestions
    {
        #region Partitioning (Q1 - Q3)
        public static void Q01_Top3MostExpensiveProducts()
        {
            var result = Source.ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C2}");
        }

        public static void Q02_Page2OfProducts()
        {
            int pageNumber = 2;
            int pageSize = 5;

            var result = Source.ProductList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            foreach (var p in result)
                Console.WriteLine(p);
        }

        public static void Q03_TakeWhilePriceLessThan25()
        {
            var result = Source.ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C2}");
        }
        #endregion

        #region Quantifiers (Q4 - Q5)
        public static void Q04_AllSeafoodInStock()
        {
            bool allInStock = Source.ProductList
                .Where(p => p.Category == "Seafood")
                .All(p => p.UnitsInStock > 0);

            Console.WriteLine($"All Seafood products in stock: {allInStock}");
        }

        public static void Q05_IdsContains9()
        {
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);

            Console.WriteLine($"IDs list contains 9: {contains9}");
        }
        #endregion

        #region Grouping (Q6 - Q9)
        public static void Q06_GroupProductsByCategoryWithCount()
        {
            var result = Source.ProductList
                .GroupBy(p => p.Category);

            foreach (var group in result)
                Console.WriteLine($"{group.Key}: {group.Count()} products");
        }

        public static void Q07_GroupProductsByCategoryProjectNames()
        {
            var result = Source.ProductList
                .GroupBy(p => p.Category, p => p.ProductName);

            foreach (var group in result)
            {
                Console.WriteLine($"=== {group.Key} ===");
                foreach (var name in group)
                    Console.WriteLine($"  - {name}");
            }
        }

        public static void Q08_CategoriesWithMoreThan3Products()
        {
            var result = Source.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3);

            foreach (var group in result)
                Console.WriteLine($"{group.Key}: {group.Count()} products");
        }

        public static void Q09_GroupCustomersByCountryQuerySyntax()
        {
            var result = from c in Source.CustomerList
                         group c by c.Country into g
                         select new
                         {
                             Country = g.Key,
                             Count = g.Count(),
                             TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                         };

            foreach (var item in result)
                Console.WriteLine($"{item.Country} | Customers: {item.Count} | TotalOrderValue: {item.TotalOrderValue:C2}");
        }
        #endregion

        #region Aggregation (Q10 - Q11)
        public static void Q10_TotalUnitsInStock()
        {
            int totalUnits = Source.ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total Units In Stock: {totalUnits}");
        }

        public static void Q11_CheapestAndMostExpensivePrice()
        {
            decimal cheapest = Source.ProductList.Min(p => p.UnitPrice);
            decimal mostExpensive = Source.ProductList.Max(p => p.UnitPrice);

            Console.WriteLine($"Cheapest Price: {cheapest:C2}");
            Console.WriteLine($"Most Expensive Price: {mostExpensive:C2}");
        }
        #endregion

        #region Set Operators (Q12 - Q14)
        public static void Q12_DistinctCategories()
        {
            var categories = Source.ProductList
                .Select(p => p.Category)
                .Distinct();

            foreach (var category in categories)
                Console.WriteLine(category);
        }

        public static void Q13_ExceptProductIds()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var result = setA.Except(setB);

            foreach (var id in result)
                Console.WriteLine(id);
        }

        public static void Q14_ExceptCountriesCaseInsensitive()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            foreach (var country in result)
                Console.WriteLine(country);
        }
        #endregion

        #region Conversion & Element Operators (Q15 - Q17)
        public static void Q15_BuildProductDictionaryAndGet18()
        {
            Dictionary<int, Product> productDict = Source.ProductList
                .ToDictionary(p => p.ProductID);

            if (productDict.TryGetValue(18, out Product? product))
                Console.WriteLine(product);
            else
                Console.WriteLine("Product with ID 18 not found.");
        }

        public static void Q16_FirstProductPriceGreaterThan50()
        {
            Product firstProduct = Source.ProductList
                .First(p => p.UnitPrice > 50);

            Console.WriteLine(firstProduct);
        }

        public static void Q17_FirstOrDefaultPriceGreaterThan500()
        {
            Product? product = Source.ProductList
                .FirstOrDefault(p => p.UnitPrice > 500);

            Console.WriteLine(product is not null ? product.ToString() : "No product found (null).");
        }
        #endregion

        #region Generation (Q18 - Q19)
        public static void Q18_MultiplicationTableFor7()
        {
            var table = Enumerable.Range(1, 12)
                .Select(n => $"7 x {n} = {7 * n}");

            foreach (var row in table)
                Console.WriteLine(row);
        }

        public static void Q19_EvenNumbersBetween1And30()
        {
            var evens = Enumerable.Range(1, 30)
                .Where(n => n % 2 == 0);

            Console.WriteLine(string.Join(", ", evens));
        }
        #endregion

        #region Combining (Q20 - Q21)
        public static void Q20_ConcatFirst3ProductsAndCompany()
        {
            // there is no company in the data source, so I will assume you meant customers instead of company
            var result = Source.ProductList
                .Select(p => p.ProductName)
                .Take(3)
                .Concat(Source.CustomerList
                    .Select(c => c.CustomerName)
                    .Take(3));

            foreach (var name in result)
                Console.WriteLine(name);
        }

        public static void Q21_ZipProductsWithCustomers()
        {
            var result = Source.ProductList
                .Zip(Source.CustomerList, (p, c) => $"{p.ProductName} sold to {c.CustomerName}");

            foreach (var line in result)
                Console.WriteLine(line);
        }
        #endregion
    }
}
