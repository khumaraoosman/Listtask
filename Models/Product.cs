using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listtask.Models
{
    public abstract class Product
    {
        private static int _id;
        public int Id { get; }
        private string _name;
        public string Name 
        {
            get 
            {
                return _name;
            }
            set 
            {
                if (string.IsNullOrEmpty(value))
                {

                    throw new Exception("Name bos ola bilmez");
                }
                else
                {
                    _name = value;
                }
            } 
        }
        private double _price;

        public double Price 
        {
            get 
            {
                return _price;

            }
            set 
            { 
                if(value < 0)
                {
                    throw new Exception("Price 0dan kicik ola bilmez");
                }
                else
                {
                    _price = value;
                }
            }
        }

        private int _stockCount;
        public int StockCount 
        {
            get 
            {
                return _stockCount;
            }
            set 
            {
                if (value < 0)
                {
                    throw new Exception("count 0dan kicik ola bilmez");
                }
                else 
                {
                    _stockCount = value;
                }
            }
        }
        public Category Category { get; set; }
        public Product(string name, double price, int stockCount, Category category)
        {
            _id++;
            Id = _id;
            Name = name;
            Price = price;
            StockCount = stockCount;
            Category = category;

        }


        public void Sell()
        {
            if (StockCount > 0)
            {
                StockCount--;
                Console.WriteLine("Mehsul satildi");
            }
            else 
            {
                throw new Exception("Mehsul stokda qalmayib");
            }


        }
        public abstract void ShowInfo();

    }
}
