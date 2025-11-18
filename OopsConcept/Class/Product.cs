using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
     public class Product
    {
        public int id;
        public string name;
        public string description;
        public int quantity;
        public decimal price;

        public void TotalPrice(decimal discount)
        {
           
            price -= (price * discount / 100);
        }

        public void DisplayProduct()
        {
            Console.WriteLine("Id = "+id);
            Console.WriteLine("Name = "+name);
            Console.WriteLine("Description = "+description);
            Console.WriteLine("Quantity = "+quantity);
            Console.WriteLine("Price = "+price);

        }





    }
    public class App
    {
        public static void M1()
        {

            Product mb = new Product();
            mb.id = 10;
            mb.name = "realme";
            mb.price = 20000;
            mb.description = "fjhdsjfdjfdjfh";
            mb.TotalPrice(10);
            mb.DisplayProduct();
            Console.WriteLine("+++++++++++++++++++++++++");
            Product mb1 = new Product();
            mb1.id = 2;
            mb1.name = "Sumsung S10";
            mb1.price = 30000;
            mb1.description = "this is Mobile";
            mb1.TotalPrice(12);
            mb1.DisplayProduct();

        }

    }

}

