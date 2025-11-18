using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance.Composition
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public char Gender { get; set; }

        public Customer()  
        {
            this.Id = 1;
            this.Name = "Dhiraj Desale";
            this.Gender = 'M';
        }

        public Customer(int id, string name, char gender)
        {
            this.Id = id;
            this.Name = name;
            this.Gender = gender;

        }

        public override string ToString()
        {
            return $"Customer[ Id: {Id}, Name: {Name},Gender: {Gender}]";
        }
    }

    public class Account
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = new Customer();
        public double Balance { get; set; }

        public Account()
        {
            this.Id = 1;
            this.Balance = 1000.0;

        }

        public Account(int id, double balance)
        {
            this.Id = id;
            this.Balance = 0.0;
        }

        public Account(int id, Customer customer, double balance)
        {
            this.Id = id;
            this.Customer = customer;
            this.Balance = balance;
        }

       

        public void Deposit(double amount)
        {
            Balance += amount;
        }
        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else
            {
                Balance -= amount;
            }
        }

        public override string ToString()
        {
            return $"Account[ Id: {Id},{Customer}, Balance: {Balance}]";
        }
    }

        public class AppD
        {
            public static void M100()
            {
                Customer customer = new Customer(2, "John Doe", 'M');
                Console.WriteLine(customer);
                Console.WriteLine("++++++++++++++++++++++++++++++++++++++++");
                Console.WriteLine();

                Account account = new Account(2, customer, 2000.0);
                Console.WriteLine(account);
                account.Deposit(500);
                Console.WriteLine("After deposit: " + account);
                Console.WriteLine("++++++++++++++++++++++++++++++++++++++++");

                account.Withdraw(300);
                Console.WriteLine("After withdrawal: " + account.Balance);
                Console.WriteLine("++++++++++++++++++++++++++++++++++++++++");
            Console.WriteLine();
            Console.WriteLine();

            Customer c1=new Customer();
            Console.WriteLine(c1);
            Console.WriteLine("++++++++++++++++++++++++++++++++++++++++");
            Account a1=new Account();
            Console.WriteLine(a1);
            a1.Deposit(200);
            Console.WriteLine("After deposit: " + a1);




        }
    }
    
}
