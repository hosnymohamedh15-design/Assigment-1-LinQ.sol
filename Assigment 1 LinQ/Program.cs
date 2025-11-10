

using DemoG01.Data;
using static DemoG01.Data.ListGenerator;
using System.Collections;


namespace Assigment_1_LinQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Restriction Operators
            #region 1-
            //var outOfStock = ProductList?.Where(p => p.UnitsInStock == 0);
            //foreach (var item in outOfStock)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 2-
            //var expensive = ProductList?.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
            //foreach (var item in expensive)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 3-
            //string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shorter = arr
            //    .Select((name, i) => new { name, idx = i })
            //    .Where(x => x.name.Length < x.idx)
            //    .Select(x => x.name);
            //foreach (var item in shorter)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            //LINQ - Ordering Operators
            #region 1-
            //var byName = ProductList?.OrderBy(p => p.ProductName);
            //foreach (var item in byName)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 2-
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Sorted = Arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Sorted)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 3-
            //var StockDesc = ProductList?.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in StockDesc)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 4-
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var sortedDigits = Arr.OrderBy(s => s.Length).ThenBy(s => s);
            //foreach (var item in sortedDigits)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion
            #region 5-
            //string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedLength = arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in sortedLength)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 6-
            //var CatAndPri = ProductList?.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in CatAndPri)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 7-
            //string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedLength = arr.OrderBy(s => s.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in sortedLength)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 8-
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var secondLReversed = Arr .Where(s => s.Length > 1 && s[1] == 'i').Reverse();
            //foreach (var item in secondLReversed)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            //LINQ – Transformation Operators
            #region 1-
            //var productNames = ProductList?.Select(p => p.ProductName);
            //foreach (var item in productNames)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 2-
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var query = words.Select(w => new
            //{
            //    Uppercase = w.ToUpper(),
            //    Lowercase = w.ToLower()
            //});

            //foreach (var item in query)
            //{
            //    Console.WriteLine($"Uppercase: {item.Uppercase}, Lowercase: {item.Lowercase}");
            //} 
            #endregion
            #region 3-
            //var projection = ProductList?.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            //foreach (var item in projection)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 4-
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matches = Arr.Select((val, idx) => new {  val, Is = val == idx });
            //foreach (var item in matches)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 5-
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = numbersA.SelectMany(a => numbersB.Where(b => a < b), (a, b) => new { a, islessthan = b });

            //foreach (var item in pairs) 
            //{ 
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 6-
            //var order = CustomerList?.SelectMany(c => c.Orders, (c, o) => new { c.CustomerID, c.CustomerName, Order = o }).Where(x => x.Order.Total < 500.00M);
            //foreach (var item in order)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion
            #region 7-
            //var ordersFrom1998O =CustomerList?.SelectMany(c => c.Orders, (c, o) => new { c.CustomerID, c.CustomerName, Order = o }).Where(x => x.Order.OrderDate.Year >= 1998);
            //foreach (var item in ordersFrom1998O)
            //{
            //    Console.WriteLine(item);

            //} 
            #endregion








        }
    }
}
