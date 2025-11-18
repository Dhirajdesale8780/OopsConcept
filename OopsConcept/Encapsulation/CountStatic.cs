using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Encapsulation
{
    class A
    {
       
            public int x = 0;//instance field  ==> Object (heap)
            public static int y = 0; //static field ==> Class (Method Area)
            public A()
            {
                x++;
                y++;
            }

        }
        class DataCount
        {


            public static void M3 ()
            {
                A ob = new A();
                Console.WriteLine("y = " + A.y);
                A ob1 = new A();
                Console.WriteLine("y = " + A.y);
                A ob2 = new A();
                Console.WriteLine("++++++++++++++++++++++++");

                Console.WriteLine("x = " + ob.x);
                Console.WriteLine("y = " + A.y);
                Console.WriteLine("++++++++++++++++++++++++");
                Console.WriteLine("x = " + ob1.x);
                Console.WriteLine("y = " + A.y);
                Console.WriteLine("++++++++++++++++++++++++");
                Console.WriteLine("x = " + ob2.x);
                Console.WriteLine("y = " + A.y);



            }
        }

   }


