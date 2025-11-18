using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
    public class Student
    {
        public int Id;
        public string Name;
        public string Course;
        public float Marks;
        public void ApplyScholarship(float percentage)
        {
            Marks += (Marks * percentage / 100);
        }

        public void DisplayStudent()
        {
            Console.WriteLine("Student Id = " + Id);
            Console.WriteLine("Student Name = " + Name);
            Console.WriteLine("Student Course = " + Course);
            Console.WriteLine("Student Marks = " + Marks);
        }
    }

    public class AppStudent
    {
        public static void M5()
        {
            Student s = new Student();
            s.Id = 1;
            s.Name = "Rahul Sharma";
            s.Course = "Computer Science";
            s.Marks = 85.5f;
            s.ApplyScholarship(5);
            s.DisplayStudent();
            Console.WriteLine("=================================================");
            Console.WriteLine();
            Student s1 = new Student();
            s1.Id = 2;
            s1.Name = "Sneha Verma";
            s1.Course = "Information Technology";
            s1.Marks = 90.0f;
            s1.ApplyScholarship(7);
            s1.DisplayStudent();
            Console.WriteLine("=================================================");
            Console.WriteLine();
            Student s2 = new Student();
            s2.Id = 3;
            s2.Name = "Amit Kumar";
            s2.Course = "Electronics";
            s2.Marks = 78.0f;
            s2.ApplyScholarship(4);
            s2.DisplayStudent();
            Console.WriteLine("=================================================");
            Console.WriteLine();
        }
    }
}
