using System;
using System.Collections.Generic;
using System.Text;
using ShopMasterAssignment02.Models;

namespace ShopMasterAssignment02.CustomReportGenerator
{
    internal class ProductTransformer
    {
        // Func<Product, string> is used because we transform each Product into a string result.
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> result = new();

            if (products is not null && products.Count > 0 && transformer is not null)
            {
                foreach (Product product in products)
                {
                    result.Add(transformer(product));
                }
            }

            return result;
        }
    }
}