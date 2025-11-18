using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class.Constructor
{
   
    public class Bank
    {
        public int AccountNo { get; set; }
        public string Name { get; set; }
        public double balance { get; set; }


        public Bank(int AccountNo, string Name, int balance)
        {
            this.AccountNo = AccountNo;
            this.Name = Name;
            this.balance = balance;

        }

        public Bank()
        {
            AccountNo = 12333;
            Name = "Aniket";
            balance = 23.0;
        }

        public void Deposit(double amount)
        {
            balance = balance + amount;

        }
        public void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance = balance - amount;
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }

        public override string ToString()
        {
            return $"AccountNo: {AccountNo}, Name: {Name}, Balance: {balance}";
        }



    }

    public class AppAc
    {
        public static void M6() { 
             Bank b1 = new Bank(123456, "Dhiraj Patil", 5000);
            b1.Deposit(5000);
            b1.Withdraw(30000);
            Console.WriteLine(b1);

            Console.WriteLine("=============================================");
            Bank b2 = new Bank();
            Console.WriteLine(b2);
        }
    }
}
