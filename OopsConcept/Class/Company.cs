using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
    public class Company
    {
        public int CompanyID;
        public string CompanyName;
        public string ComponyType;
        public string CompanyDescription;
        public string CompanyLocation;

        public void DisplayCompany()
        {
            Console.WriteLine("Company ID = " + CompanyID);
            Console.WriteLine("Company Name = " + CompanyName);
            Console.WriteLine("Company Type = " + ComponyType);
            Console.WriteLine("Company Description = " + CompanyDescription);
            Console.WriteLine("Company Location = " + CompanyLocation);
        }

    }

    public class AppCompany
    {
        public static void M10()
        {
            Company comp = new Company();
            comp.CompanyID = 201;
            comp.CompanyName = "Tech Solutions";
            comp.ComponyType = "IT Services";
            comp.CompanyDescription = "Provides software development and IT consulting services.";
            comp.CompanyLocation = "New York, USA";
            comp.DisplayCompany();
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Company comp1 = new Company();
            comp1.CompanyID = 202;
            comp1.CompanyName = "Green Energy Corp";
            comp1.ComponyType = "Renewable Energy";
            comp1.CompanyDescription = "Focuses on solar and wind energy solutions.";
            comp1.CompanyLocation = "San Francisco, USA";
            comp1.DisplayCompany();
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Company comp2 = new Company();
            comp2.CompanyID = 203;
            comp2.CompanyName = "HealthPlus";
            comp2.ComponyType = "Healthcare";
            comp2.CompanyDescription = "Offers healthcare services and medical products.";
            comp2.CompanyLocation = "Chicago, USA";
            comp2.DisplayCompany();
            Console.WriteLine("=====================================");
            Console.WriteLine();
        }
    }
}
