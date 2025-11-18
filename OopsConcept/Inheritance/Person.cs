using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
   public class Person
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public Person()
        {
            Name = "Piyush";
            Address = "Vishakapattanam";
        }

        public Person(string name, string address)
        {
            this.Name = name;
            this.Address = address;
        }
        public override string ToString()
        {
            return $"Person[ Name: {this.Name}, Address: {this.Address} ]";
        }


    }
    public class Student:Person
    {
        public string Program { get; set; }
        public int Year { get; set; }
        public double Fee { get; set; }
        public Student() 
        {
            Program = "BCA";
            Year = 2023;
            Fee = 5000.20;
        }


        public Student(string name, string address, string program, int year, double fee) : base(name, address)
        {
            Program = program;
            Year = year;
            Fee = fee;
        }

        public override string ToString()
        {
            return $"Student[ Name: {this.Name}, Address: {this.Address}, Program: {this.Program}, Year: {this.Year}, Fee: {this.Fee} ]";
        }


    }
    public class Staff: Person
    {
        public string School { get; set; }
        public double Pay { get; set; }

        public Staff()
        {
            School = "LPK Shinde Vidyalay";
            Pay = 23000.0;
        }

        public Staff(string name, string address, string school, double pay) : base(name, address)
        {
            School = school;
            Pay = pay;
        }
        public override string ToString()
        {
            return $"Staff[ Name: {this.Name}, Address: {this.Address}, School: {this.School}, Pay: {this.Pay} ]";
        }

    }

    public class AppPersonn
    {
        public static void M3()
        {
            Person p=new Person();
            Console.WriteLine(p);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            Person p1 = new Person("Dhiraj","Jalgaon MH");
            Console.WriteLine(p1);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            Student s=new Student();
            Console.WriteLine(s);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            Student s1 = new Student("Rohit Patil","Pune MH","BBA",2022,6000.50);
            Console.WriteLine(s1);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            Staff st=new Staff();
            Console.WriteLine(st);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            Staff st1 = new Staff("Aniket Kshetre","Delhi University","St.Xaviers School",35000.0);
            Console.WriteLine(st1);
            Console.WriteLine("=====================================");
            Console.WriteLine();
        }
    }
}
