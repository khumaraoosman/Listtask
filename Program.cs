using listtask.Models;
using System.Diagnostics;
using System.Net.Http.Headers;

namespace listtask
{
    public class Program
    {
        static void Main(string[] args)
        {
            
          
            
            Category category;
            Store store = new Store();
            string choose;
            
            do{
                Console.WriteLine("1.Mehsul elave et");
                Console.WriteLine("2.Butun mehsullari goster");
                Console.WriteLine("3.Category ile axtar");
                Console.WriteLine("4.Mehsul sec");
                Console.WriteLine("5.Laptoplara endirim et");
                Console.WriteLine("6.Mehsul sil");
                Console.WriteLine("0.Cixis");

                choose = Console.ReadLine();
                switch (choose) 
                {
                    case "1":
                        Console.WriteLine("Mhesul adin daxil edin:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Qiymetin daxil edin:");
                        double price = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Stock sayini daxil et:");
                        int stock = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Processor daxil edin:");
                        string processor = Console.ReadLine();
                        Console.WriteLine("Storage daxil et:");
                        string storage = Console.ReadLine();
                       
                        Laptop laptop = new Laptop(name, price, stock, processor, storage, Category.Laptop);
                        store.AddProduct(laptop);

                        break;
                    case "2":
                        store.GetAllProducts();
                        break;
                    case "3":
                        Console.WriteLine("Category sec:0.Phone\r\n 1.Laptop\r\n2.Tablet\r\n3.Accessory");
                        int data = Convert.ToInt32(Console.ReadLine());
                        store.GetProductsByCategory((Category)data);
                        break;
                    case "4":
                        Console.WriteLine("Mehsulu sec");
                        int mehsul = Convert.ToInt32(Console.ReadLine());
                        store.SellProduct(mehsul);
                        break;
                    case "5":
                        Console.WriteLine("Endirim faiz");
                        double percent = Convert.ToDouble(Console.ReadLine());
                        store.DiscountLaptops(percent);
                        break;
                    case "6":
                        Console.WriteLine("silmek istediyiniz mehsulun id:");
                        int remove = Convert.ToInt32(Console.ReadLine());
                        store.RemoveProductById(remove);
                        break;
                    case "0":
                        Console.WriteLine("cixis edildi");
                        break;
                    default:
                        
                        Console.WriteLine("sehvdir");
                        break;
                }







            } while(choose  != "0");

            
        }
    }
}
