using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class.Constructor
{
    public class Employe
    {
        public int id;
        public string name;
        public double salary;

        public void Display()
        {
            Console.WriteLine("Id: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Salary: " + salary);
        }

        public Employe(int id, string name, double salary) 
        {
            this.id = id;
            this.name = name;
            this.salary = salary;
          
        }

        public Employe()
        {
            id= 2;
            name= "Aniket";
            salary= 23000.0;
        }

    }
    public class AppEmploye
    {
        public static void M10()
        {
            Employe emp = new Employe(1,"Dhiraj",25000);
            emp.Display();
            Console.WriteLine("=============================================");
            Console.WriteLine();
            Employe emp1=new Employe();
            emp1.Display();


            

        }
    }
}
