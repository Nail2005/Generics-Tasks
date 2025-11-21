using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._11._2025OnlineShoppingTask
{
    public class ShoppingCard
    {
        private List<Product> items;

        public ShoppingCard()
        {
            items = new List<Product>();
        }

        public void AddProduct(Product product)
        {
            items.Add(product);
        }

        public void RemoveProduct(int productId)
        {
            foreach (var item in items)
            {
                if (item.Id == productId)
                {
                    items.Remove(item);
                    break;
                }
            }
        }

        public decimal CalculateTotalPrice()
        {
            decimal total = 0;
            foreach (var item in items)
            {
                total += item.Price;
            }
            return total;
        }

        public string DisplayItems()
        {
            string info = "";
            foreach (var item in items)
            {
                info += $"Name: {item.Name}, Price: {item.Price}\n";
            }

            if (info == "")
            {
                return "Səbətiniz boşdur.";
            }
            else
            {
                return info;
            }
        }


    }
}
