using ShopMasterAssignment02.CustomReportGenerator;
using ShopMasterAssignment02.Models;
using ShopMasterAssignment02.SmartProductSearch;

namespace ShopMasterAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = Helper.GetCatalog();

            #region Task 01: Smart Product Search (Func<Product, bool>)
            // Func<Product, bool> allows flexible, reusable filtering via lambdas.
            List<Product> electronics = ProductSearcher.SearchProducts(catalog, p => p.Category == "Electronics");
            Helper.PrintProducts("Electronics", electronics);

            List<Product> under50 = ProductSearcher.SearchProducts(catalog, p => p.Price < 50);
            Helper.PrintProducts("Under $50", under50);

            List<Product> inStock = ProductSearcher.SearchProducts(catalog, p => p.Stock > 0);
            Helper.PrintProducts("In Stock", inStock);

            List<Product> clothingUnder100 = ProductSearcher.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            Helper.PrintProducts("Clothing Under $100", clothingUnder100);
            #endregion

            #region Task 03.1: Print Reports (Action<Product>)
            // Action<Product> is used because the caller controls formatting with void output.
            Console.WriteLine("--- Short Report ---");
            ReportPrinter.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();

            Console.WriteLine("--- Detailed Report ---");
            ReportPrinter.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();
            #endregion

            #region Task 03.2: Transform Products (Func<Product, string>)
            // Func<Product, string> maps each Product to a formatted string.
            List<string> summaryList = ProductTransformer.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            Console.WriteLine("--- Summary List ---");
            summaryList.ForEach(Console.WriteLine);
            Console.WriteLine();

            List<string> priceLabels = ProductTransformer.TransformProducts(
                catalog,
                p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}"
            );
            Console.WriteLine("--- Price Labels ---");
            priceLabels.ForEach(Console.WriteLine);
            Console.WriteLine();
            #endregion

            #region Task 03.3: Filter Products (Predicate<Product>)
            // Predicate<Product> represents a single-argument boolean test for low-stock products.
            List<Product> lowStock = ProductFilter.FilterProducts(catalog, p => p.Stock < 20);
            Console.WriteLine("--- Low-Stock Alert ---");
            foreach (Product p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            #endregion

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}