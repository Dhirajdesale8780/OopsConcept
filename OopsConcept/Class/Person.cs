using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
    public class Person
    {
        public int personId;
        public string personName;
        public string personAddress;
        public long personPhone;

        public void PhoneNumber(long Valid)
        {
            if (Valid.ToString().Length == 10)
            {
                personPhone = Valid;
            }
            else
            {
                Console.WriteLine("Invalid Phone Number");
            }
        }

        public void DisplayPerson()
        {
            Console.WriteLine("Person Id = " + personId);
            Console.WriteLine("Person Name = " + personName);
            Console.WriteLine("Person Address = " + personAddress);
            Console.WriteLine("Person Phone = " + personPhone);

        }

    }



    public class AppPerson
    {
        public static void M2()
        {
            Person p = new Person();
            p.personId = 101;
            p.personName = "Dhiraj Desale";
            p.personAddress = "Pune, Maharashtra";
            p.PhoneNumber(98765432111);
            p.DisplayPerson();
            Console.WriteLine("+++++++++++++++++++++++++");

            Person p1 = new Person();
            p1.personId = 102;
            p1.personName = "Aniket Kshetre";
            p1.personAddress = "Mumbai, Maharashtra";
            p1.PhoneNumber(9876543210);
            p1.DisplayPerson();
            Console.WriteLine("+++++++++++++++++++++++++");

            Person p2 = new Person();
            p2.personId = 103;
            p2.personName = "Piyush Patil";
            p2.personAddress = "Nagpur, Maharashtra";
            p2.PhoneNumber(9123456780);
            p2.DisplayPerson();
            Console.WriteLine("+++++++++++++++++++++++++");



        }
    }
}

