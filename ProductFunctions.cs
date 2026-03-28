using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ShopMaster
{
    public static class ProductFunctions
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var prod in products)
            {
                if (filter(prod))
                    result.Add(prod);
            }
            return result;
        }

        public static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (var prod in products)
            {
                printAction(prod);
            }
        }

        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
        {
            List<TResult> result = new List<TResult>();
            foreach (var prod in products)
            {
                result.Add(transformer(prod));
            }
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();
            foreach (var prod in products)
            {
                if (condition(prod))
                    result.Add(prod);
            }
            return result;
        }
    }
}
