using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listtask.Models
{
    public class Laptop : Product, IDiscountable
    {
        
        public string Processor { get; set; }
        public string StoreCapacity { get; set; }

        public Laptop(string name, double price, int stockCount, string processor, string storeCapacity, Category category) : base(name, price, stockCount, category)
        {
            Processor = processor;
            StoreCapacity = storeCapacity;

        }
        public override void ShowInfo()
        {
            Console.WriteLine($"ID:{Id}, Name:{Name}, Price:{Price}, Stock:{StockCount},Category:{Category}, Processor:{Processor},Storage:{StoreCapacity}");
        }

        public void Discount(double percentage)
        {
            if (percentage <= 0 || percentage > 100)
            {
                Console.WriteLine("0dan kicik  ve 100den boyuk ola bilmez");
                return;
            }
            Price = Price - (Price * percentage / 100);
            Console.WriteLine($"Laptop:{percentage}% endirim. Yeni qiymet:{Price}");

           
        }

    }
}
