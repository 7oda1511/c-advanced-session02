using System;
using System.Collections.Generic;
using System.Text;
using ShopMasterAssignment02.Models;

namespace ShopMasterAssignment02.CustomReportGenerator
{
    internal class ReportPrinter
    {
        // Action<Product> is used because printing has no return value (void) and takes 1 parameter.
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            if (products is not null && products.Count > 0 && action is not null)
            {
                foreach (Product product in products)
                {
                    action(product);
                }
            }
        }
    }
}