using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Polymarphism
{
    public class Printer
    {
        public int print(int a)
        {
            return a;
        }

        public string print(string a)
        {
            return a;
        }

        public double print(double a)
        {
            return a;
        }
        public bool print(bool a)
        {
            return a;
        }
       
       

    }
    public class AppPrinter
    {
       public static void Show()
        {
            Printer printer = new Printer();
            Console.WriteLine("Printing Integer: " + printer.print(100));
            Console.WriteLine("Printing String: " + printer.print("Hello World"));
            Console.WriteLine("Printing Double: " + printer.print(99.99));
            Console.WriteLine("Printing Boolean: " + printer.print(true));
        }


    }
}
