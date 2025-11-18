using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
     public class Country
    {
        public int CountryID;
        public string CountryName;
        public string CountryCode;
        public void DisplayCountry()
        {
            Console.WriteLine("Country ID = " + CountryID);
            Console.WriteLine("Country Name = " + CountryName);
            Console.WriteLine("Country Code = " + CountryCode);
        }
    }

    public class AppCountry 
    { 
        public static  void M9()
        {
            Country c = new Country();
            c.CountryID = 101;
            c.CountryName = "India";
            c.CountryCode = "IN";
            c.DisplayCountry();
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Country c1 = new Country();
            c1.CountryID = 102;
            c1.CountryName = "United States";
            c1.CountryCode = "US";
            c1.DisplayCountry();
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Country c2 = new Country();
            c2.CountryID = 103;
            c2.CountryName = "Canada";
            c2.CountryCode = "CA";
            c2.DisplayCountry();
            Console.WriteLine("=====================================");
            Console.WriteLine();
        }

    }
}
