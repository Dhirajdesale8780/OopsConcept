using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
   public class Watch
    {
        public int watchId;
        public string watchBrand;
        public string watchType;
        public decimal watchPrice;
        public void DiscountWatch(decimal discount)
        {
            watchPrice -= (watchPrice * discount / 100);
        }

        public void DisplayWatch()
        {
            Console.WriteLine("Watch Id = " + watchId);
            Console.WriteLine("Watch Brand = " + watchBrand);
            Console.WriteLine("Watch Type = " + watchType);
            Console.WriteLine("Watch Price = " + watchPrice);
        }
    }
    public class AppWatch
    {
        public static void M4()
        {
            Watch w = new Watch();
            w.watchId = 301;
            w.watchBrand = "FASTRACK";
            w.watchType = "Analog";
            w.watchPrice = 2500;
            w.DiscountWatch(10);
            w.DisplayWatch();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Watch w1 = new Watch();
            w1.watchId = 302;
            w1.watchBrand = "TIMEX";
            w1.watchType = "Digital";
            w1.watchPrice = 4000;
            w1.DiscountWatch(15);
            w1.DisplayWatch();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Watch w2 = new Watch();
            w2.watchId = 303;
            w2.watchBrand = "CASIO";
            w2.watchType = "Smartwatch";
            w2.watchPrice = 8000;
            w2.DiscountWatch(5);
            w2.DisplayWatch();
            Console.WriteLine("=================================================");
            Console.WriteLine();

        }
    }
}
