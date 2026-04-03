using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listtask.Models
{
    public class Phone : Product
    {
        public int CameraMegapixel { get; set; }
        public int Ram { get; set; }
        public Phone(string name, double price, int stockCount, int cameraMegapixel, int ram, Category category) : base(name,price, stockCount, category)
        {
            CameraMegapixel = cameraMegapixel;
            Ram = ram;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"ID:{Id}, Name:{Name}, Price:{Price}, Stockcount:{StockCount}, Category:{Category}, Cameramegapixel:{CameraMegapixel}, Ram:{Ram}Gb");
        }
    }
}
