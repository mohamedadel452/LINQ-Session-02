using System;

namespace LINQ_Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunQuestion("Q01 — Top 3 Most Expensive Products", LinqQuestions.Q01_Top3MostExpensiveProducts);
            RunQuestion("Q02 — Page 2 of Products (Page Size = 5)", LinqQuestions.Q02_Page2OfProducts);
            RunQuestion("Q03 — TakeWhile UnitPrice < $25 (Ordered by Price)", LinqQuestions.Q03_TakeWhilePriceLessThan25);
            RunQuestion("Q04 — Check if ALL Seafood Products Are in Stock", LinqQuestions.Q04_AllSeafoodInStock);
            RunQuestion("Q05 — Check if ID List Contains 9", LinqQuestions.Q05_IdsContains9);
            RunQuestion("Q06 — Group Products by Category with Count", LinqQuestions.Q06_GroupProductsByCategoryWithCount);
            RunQuestion("Q07 — Group Products by Category (Product Names Only)", LinqQuestions.Q07_GroupProductsByCategoryProjectNames);
            RunQuestion("Q08 — Categories with More Than 3 Products", LinqQuestions.Q08_CategoriesWithMoreThan3Products);
            RunQuestion("Q09 — Group Customers by Country (Query Syntax)", LinqQuestions.Q09_GroupCustomersByCountryQuerySyntax);
            RunQuestion("Q10 — Total Units in Stock Across All Products", LinqQuestions.Q10_TotalUnitsInStock);
            RunQuestion("Q11 — Cheapest and Most Expensive Product Prices", LinqQuestions.Q11_CheapestAndMostExpensivePrice);
            RunQuestion("Q12 — Distinct List of Product Categories", LinqQuestions.Q12_DistinctCategories);
            RunQuestion("Q13 — Product IDs in setA but NOT in setB", LinqQuestions.Q13_ExceptProductIds);
            RunQuestion("Q14 — Countries in list1 but NOT in list2 (Case-Insensitive)", LinqQuestions.Q14_ExceptCountriesCaseInsensitive);
            RunQuestion("Q15 — Dictionary<int, Product> & Retrieve ID = 18", LinqQuestions.Q15_BuildProductDictionaryAndGet18);
            RunQuestion("Q16 — First Product with Price > $50", LinqQuestions.Q16_FirstProductPriceGreaterThan50);
            RunQuestion("Q17 — FirstOrDefault Product with Price > $500", LinqQuestions.Q17_FirstOrDefaultPriceGreaterThan500);
            RunQuestion("Q18 — Multiplication Table Row for 7", LinqQuestions.Q18_MultiplicationTableFor7);
            RunQuestion("Q19 — Even Numbers Between 1 and 30", LinqQuestions.Q19_EvenNumbersBetween1And30);
            RunQuestion("Q20 — Concat First 3 Products & First 3 Customers", LinqQuestions.Q20_ConcatFirst3ProductsAndCustomers);
            RunQuestion("Q21 — Zip Products with Customers", LinqQuestions.Q21_ZipProductsWithCustomers);
        }

        private static void RunQuestion(string title, Action questionAction)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('=', 65));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 65));
            Console.ResetColor();

            questionAction();

            Console.WriteLine();
        }
    }
}
