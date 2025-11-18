using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Polymarphism
{
    public class Greet
    {
        public int SayHello(int age)
        {
            return age;
        }

        public string SayHello(string name)
        {
            return name;
        }
        public string SayHello(string name, int age) {
            return name + age;
        }

    }
    public class AppGreet
    {
        public static void Show()
        {
            Greet g1=new Greet();
            Console.WriteLine("Age is: "+g1.SayHello(23));
            Console.WriteLine("Name is: "+g1.SayHello("Dhiraj Desale"));
            Console.WriteLine("Name & age is: " + g1.SayHello("Dhiraj Desale "  ,23));
            Console.WriteLine("=======================================================");
        }
    }
}
