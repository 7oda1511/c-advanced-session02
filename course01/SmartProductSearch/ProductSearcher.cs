using System;
using System.Collections.Generic;
using System.Text;
using ShopMasterAssignment02.Models;

namespace ShopMasterAssignment02.SmartProductSearch
{
    internal class ProductSearcher
    {
        // Func<Product, bool> is used here because the filter takes Product and returns bool,
        // and can be passed directly as a lambda expression without declaring a custom delegate.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();

            if (products is not null && products.Count > 0 && filter is not null)
            {
                foreach (Product product in products)
                {
                    if (filter(product))
                        result.Add(product);
                }
            }

            return result;
        }
    }
}