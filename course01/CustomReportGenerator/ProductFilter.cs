using System;
using System.Collections.Generic;
using System.Text;
using ShopMasterAssignment02.Models;

namespace ShopMasterAssignment02.CustomReportGenerator
{
    internal class ProductFilter
    {
        // Predicate<Product> is used to express a single-parameter boolean condition (Stock < 20).
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new();

            if (products is not null && products.Count > 0 && predicate is not null)
            {
                foreach (Product product in products)
                {
                    if (predicate(product))
                        result.Add(product);
                }
            }

            return result;
        }
    }
}