using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance.Composition
{
    public class Customerr
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Discount { get; set; }

        public Customerr()
        {
            this.Id = 101;
            this.Name = "Dhiraj Desale";
            this.Discount = 10;

        }

        public Customerr(int id, string name, int discount)
        {
            this.Id = id;
            this.Name = name;
            this.Discount = discount;
        }
        public override string ToString()
        {
            return $"Customer[ Id: {Id}, Name: {Name}, Discount: {Discount}]";
        }

        

    }
    public class Invoice
    {
        public int Id { get; set; }
        public Customerr Customer { get; set; }
        public double Amount { get; set; }

        public Invoice()
        {
            this.Id = 201;
            this.Customer = new Customerr();
            this.Amount = 1500.0;
        }

        public Invoice(int id, Customerr customer, double amount)
        {
            this.Id = id;
            this.Customer = customer;
            this.Amount = amount;
        }
        
        public double GetAmountAfterDiscount()
        {
            double discountAmount = (Amount * Customer.Discount) / 100;
            return Amount - discountAmount;
        }
        public override string ToString()
        {
            return $"Invoice[ Id: {Id}, {Customer}, Amount: {Amount}]";
        }
    }

    public class AppInvoice
    {
        public static void M1 ()
        {
            Customerr customer = new Customerr(102, "John Doe", 15);
            Invoice invoice = new Invoice(202, customer, 2000.0);
            Console.WriteLine(invoice);
            Console.WriteLine("Amount after discount: " + invoice.GetAmountAfterDiscount());
            Console.WriteLine("============================================================");
            Console.WriteLine();

            Customerr c1 = new Customerr();
            Console.WriteLine(c1);
            Console.WriteLine("============================================================");
            Console.WriteLine();

            Invoice invoice1 = new Invoice();    
           Console.WriteLine(invoice1);
            Console.WriteLine("Amount after discount: " + invoice1.GetAmountAfterDiscount());
            Console.WriteLine("============================================================");
            Console.WriteLine();


        }
        
    }
}
