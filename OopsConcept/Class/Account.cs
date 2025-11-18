using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
   public class Account
    {
        public int accountNo;
        public string accountHolderName;
        public string accountType;
        public decimal accountBalance;
        public void Deposit(decimal amount)
        {
            accountBalance = accountBalance + amount;

        }
        public void Withdraw(decimal amount)
        {
            if (amount <= accountBalance)
            {
                accountBalance = accountBalance-amount;
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }
        public void DisplayAccount()
        {
            Console.WriteLine("Account Number = " + accountNo);
            Console.WriteLine("Account Holder Name = " + accountHolderName);
            Console.WriteLine("Account Type = " + accountType);
            Console.WriteLine("Account Balance = " + accountBalance);
        }

    }
    public class AppAccount
    {
        public static void M6()
        {
            Account a = new Account();
            a.accountNo = 401;
            a.accountHolderName = "Vikram Singh";
            a.accountType = "Savings";
            a.accountBalance = 10000;
            a.Deposit(5000);
            a.Withdraw(30000);
            a.DisplayAccount();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Account a1 = new Account();
            a1.accountNo = 402;
            a1.accountHolderName = "Neha Gupta";
            a1.accountType = "Current";
            a1.accountBalance = 20000;
            a1.Deposit(7000);
            a1.Withdraw(25000);
            a1.DisplayAccount();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Account a2 = new Account();
            a2.accountNo = 403;
            a2.accountHolderName = "Rohan Mehta";
            a2.accountType = "Savings";
            a2.accountBalance = 15000;
            a2.Deposit(4000);
            a2.Withdraw(10000);
            a2.DisplayAccount();
            Console.WriteLine("=================================================");
            Console.WriteLine();

        }
    }
}
