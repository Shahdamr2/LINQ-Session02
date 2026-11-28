using System.Reflection.Metadata;

namespace LINQ_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ProductList = new[]
            {
                new { ProductID = 1, ProductName = "Salmon", Category = "Seafood", UnitPrice = 25, UnitsInStock = 40 },
                new { ProductID = 2, ProductName = "Mustard", Category = "Condiments", UnitPrice = 18, UnitsInStock = 33 },
                new { ProductID = 3, ProductName = "Chai", Category = "Beverages", UnitPrice = 30, UnitsInStock = 20 },
                new { ProductID = 4, ProductName = "Crab", Category = "Seafood", UnitPrice = 60, UnitsInStock = 0 },
                new { ProductID = 5, ProductName = "Olive Oil", Category = "Condiments", UnitPrice = 45, UnitsInStock = 15 },
                new { ProductID = 6, ProductName = "Coffee", Category = "Beverages", UnitPrice = 80, UnitsInStock = 50 },
                new { ProductID = 7, ProductName = "Tuna", Category = "Seafood", UnitPrice = 55, UnitsInStock = 25 },
                new { ProductID = 8, ProductName = "Sugar", Category = "Condiments", UnitPrice = 10, UnitsInStock = 100 },
                new { ProductID = 9, ProductName = "Tea", Category = "Beverages", UnitPrice = 35, UnitsInStock = 30 },
                new { ProductID = 10, ProductName = "Lobster", Category = "Seafood", UnitPrice = 90, UnitsInStock = 12 }
            };

            var customers = new[]
            {
                new
                {
                    CompanyName = "Company A",
                    Country = "Egypt",
                    Orders = new[]
                    {
                        new { OrderValue = 1000 },
                        new { OrderValue = 500 }
                    }
                },
                new
                {
                    CompanyName = "Company B",
                    Country = "Egypt",
                    Orders = new[]
                    {
                        new { OrderValue = 2000 }
                    }
                },
                new
                {
                    CompanyName = "Company C",
                    Country = "USA",
                    Orders = new[]
                    {
                        new { OrderValue = 3000 }
                    }
                },
                new
                {
                    CompanyName = "Company D",
                    Country = "UK",
                    Orders = new[]
                    {
                        new { OrderValue = 1500 }
                    }
                }
            };
            #region Question01
            //var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach(var product in result)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}

            #endregion
            #region Question02
            //var result = ProductList.Skip(5).Take(5);
            //foreach (var product in result)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            #endregion
            #region Question03
            //var result = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

            //foreach (var product in result)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            #endregion
            #region Question04

            //var result = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            //Console.WriteLine(result);

            #endregion
            #region Question05

            //int[] ids = { 3, 9, 13, 18 };

            //var result = ids.Contains(9);

            //Console.WriteLine(result);

            #endregion
            #region Question06

            //var result = ProductList.GroupBy(p => p.Category);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"{group.Key} - {group.Count()}");
            //}

            #endregion
            #region Question07

            //var result = ProductList.GroupBy(p => p.Category).Select(g => new
            //    {
            //        Category = g.Key,
            //        ProductNames = g.Select(p => p.ProductName)
            //    });

            //foreach (var group in result)
            //{
            //    Console.WriteLine(group.Category);

            //    foreach (var name in group.ProductNames)
            //    {
            //        Console.WriteLine($"  {name}");
            //    }
            //}

            #endregion
            #region Question08

            //var result = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => g.Key);

            //foreach (var category in result)
            //{
            //    Console.WriteLine(category);
            //}

            #endregion
            #region Question09

            //var result =
            //    from c in customers
            //    group c by c.Country into countryGroup
            //    select new
            //    {
            //        Country = countryGroup.Key,
            //        Count = countryGroup.Count(),
            //        TotalOrderValue = countryGroup.Sum(c => c.Orders.Sum(o => o.OrderValue))
            //    };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(
            //        $"{item.Country} - Count: {item.Count} - Total: {item.TotalOrderValue}");
            //}

            #endregion
            #region Question10

            //var result = ProductList.Sum(p => p.UnitsInStock);

            //Console.WriteLine(result);

            #endregion
            #region Question11

            //var cheapest = ProductList.Min(p => p.UnitPrice);
            //var expensive = ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"Cheapest Price: {cheapest}");
            //Console.WriteLine($"Most Expensive Price: {expensive}");

            #endregion
            #region Question12

            //var result = ProductList.Select(p => p.Category).Distinct();

            //foreach (var category in result)
            //{
            //    Console.WriteLine(category);
            //}

            #endregion
            #region Question13

            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            //foreach (var id in result)
            //{
            //    Console.WriteLine(id);
            //}

            #endregion
            #region Question14

            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2,StringComparer.OrdinalIgnoreCase);

            //foreach (var country in result)
            //{
            //    Console.WriteLine(country);
            //}

            #endregion
            #region Question15

            //var productDictionary = ProductList.ToDictionary(p => p.ProductID,p => p);

            //if (productDictionary.TryGetValue(18, out var product))
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("Product not found");
            //}

            #endregion
            #region Question16

            //var result = ProductList.First(p => p.UnitPrice > 50);

            //Console.WriteLine($"{result.ProductName} - {result.UnitPrice}");

            #endregion
            #region Question17

            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //if (result != null)
            //{
            //    Console.WriteLine(result.ProductName);
            //}
            //else
            //{
            //    Console.WriteLine("No product found");
            //}

            #endregion
            #region Question18

            //var result = Enumerable.Range(1, 10).Select(n => 7 * n);

            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //}

            #endregion
            #region Question19

            //var result = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //}

            #endregion
            #region Question20

            //var productNames = ProductList.Take(3).Select(p => p.ProductName);

            //var companyNames = customers.Take(3).Select(c => c.CompanyName);

            //var result = productNames.Concat(companyNames);

            //foreach (var name in result)
            //{
            //    Console.WriteLine(name);
            //}

            #endregion
            #region Question21

            var result = ProductList.Zip(customers, (p, c) =>$"{p.ProductName} sold to {c.CompanyName}");

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

            #endregion
        }
    }
}
