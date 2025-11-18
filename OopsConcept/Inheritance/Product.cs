using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
   public class Product
    {
        public int Id { get; set; }
       
        public Product() 
        {
            this.Id = 1;
           
        }
        public Product(int id)
        {
            this.Id = id;
           
        }
        public override string ToString()
        {
            return $"Product[ Id: {this.Id} ]";
        }

    }
    public class HomeProduct: Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public HomeProduct()
        {
            this.Name = "Sofa";
            this.Price = 23000.0;
        }

        public HomeProduct(int id,string name, double price) : base(id) 
        { 
            this.Name = name;
            this.Price = price;
        }

        public override string ToString()
        {
            return $"Id={Id},Name{Name},Price={Price}";
        }

    }
    public class AppProduct
    {
        public static void MainProduct()
        {
            Product p = new Product();
            Console.WriteLine(p);
            Console.WriteLine("===========================");
            Console.WriteLine();

            HomeProduct homeProduct = new HomeProduct();
            Console.WriteLine(homeProduct);
            Console.WriteLine();

            HomeProduct homeProduct1 = new HomeProduct(2,"Table",2300);

            Console.WriteLine(homeProduct1);
           

        }
    }
}
