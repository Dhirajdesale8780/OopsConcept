using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Encapsulation.Static
{
    public class BankAccount
    {
        public static string BankName = "HDFC Bank";
        public double Balance=0.0;

        

        public void Deposit(double amount)
        {
            Balance = Balance + amount;

        }
        public static void DisplayBankName()
        {
            Console.WriteLine("Bank Name: " + BankName);
        }

    }
    public class AppBankAccount 
    {
        public static void M2()
        {
            BankAccount.DisplayBankName();
            BankAccount account1 = new BankAccount();
            account1.Deposit(1000);
            Console.WriteLine("Account 1 Balance: " + account1.Balance);
            Console.WriteLine("=======================================");
            Console.WriteLine();

            BankAccount account2 = new BankAccount();
          
            account2.Deposit(2000);
            Console.WriteLine("Account 2 Balance: " + account2.Balance);
        }


    }
}
