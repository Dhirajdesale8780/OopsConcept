using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
    public class Country
    {
        public string Name { get; set; }

        public Country()
        {
            this.Name = "India";
        }

        public Country(string name)
        { 
            this.Name = name;
        }



    }
    public class  State:Country
    {
       public string StateName { get; set; }
        public State() 
        {
            this.StateName = "Maharashtra";
        }
        public State(string name,string stateName):base(name) 
        {
            this.StateName = stateName;
        }


        
    }
    public class District : State
    {
        public string DistrictName { get; set; }
        public District()
        {
            this.DistrictName = "Pune";
        }

        public District(string name,string statename,string districtName):base(name, statename) 
        {
            this.DistrictName = districtName;
        }

        public override string ToString() 
        {
            return $"CountryName={base.Name},StateName={base.StateName},DistrictName={this.DistrictName}";
        }
    }

    public class Sss
    {
        public static void M3()
        {
          District d1 = new District();
            Console.WriteLine(d1);



        }
    }
}
