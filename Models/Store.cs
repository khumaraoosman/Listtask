using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listtask.Models
{
    public class Store
    {
        public List<Product> Products = new List<Product>();
        public string StoreName { get; set; }
        public void AddProduct(Product product)
        {
            Products.Add(product);
        }
        public void GetProductsByCategory(Category category)
        {
            foreach( Product product in Products)
            {
               if(product.Category == category)
                {
                    product.ShowInfo();
                }
            }
        }
        public void GetAllProducts() 
        {
            foreach(Product product in Products)
            {
                product.ShowInfo();
            }
        }
        public void RemoveProductById(int id)
        {
            Product found = Products.Find(x => x.Id == id);
            if(found != null)
            {
                Products.Remove(found);
                Console.WriteLine("mehsul silindi");
            }
            else
            {
                Console.WriteLine("Mehsul yoxdur");
            }
        }
        public void SellProduct(int id)
        {
            Product found = Products.Find(x => x.Id == id);
            if(found != null)
            {
                found.Sell();
                Console.WriteLine("satildi");

            }
            else
            {
                Console.WriteLine("tapilmadi");
            }
        }
        public void  DiscountLaptops(double percentage)
        {
            foreach(Product product in Products)
            {
                if(product is Laptop laptop)
                {
                    laptop.Discount(percentage);  
                }

              
                
            }
        }
        public void FilterProductByPrice(double minPrice, double maxPrice)
        {
            foreach (Product product in Products)
            {
                if(product.Price >= minPrice && product.Price <= maxPrice)
                {
                    product.ShowInfo();
                }
            }
        }
    }
}
