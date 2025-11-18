using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Polymarphism
{
    public class MathHelper
    {
        public int GetAdd(int x, int y)
        {
            return x + y;
        }

        public double GetAdd(double x, double y)
        {
            return x + y;
        }
        public float GetAdd(float x, float y)
        {
            return x + y;
        }
        public decimal GetAdd(decimal x, decimal y)
        {
            return x + y;
        }

        public int GetSub(int x, int y)
        {
            if (x > y)
                return x - y;
            else
                return y - x;
        }

        public double GetSub(double x, double y)
        {
            if (x > y)
                return x - y;
            else
                return y - x;
        }
        public float GetSub(float x, float y)
        {
            if (x > y)
                return x - y;
            else
                return y - x;
        }
        public decimal GetSub(decimal x, decimal y)
        {
            if (x > y)
                return x - y;
            else
                return y - x;
        }






    }
    public class AppMathHelper
    {
        public static void MainMathHelper()
        {
            MathHelper mh = new MathHelper();
            Console.WriteLine("Addition of int: " + mh.GetAdd(10, 20));
            Console.WriteLine("Addition of double: " + mh.GetAdd(10.5, 20.3));
            Console.WriteLine("Addition of float: " + mh.GetAdd(10f, 20.3f));
            Console.WriteLine("Addition of decimal: " + mh.GetAdd(10.5, 20.3));
            Console.WriteLine("==================================================");
            Console.WriteLine();

            MathHelper mh1= new MathHelper();
            Console.WriteLine("Sub of int: " +mh.GetSub(20,30));
            Console.WriteLine("Sub of double: " + mh.GetSub(50.5, 20.3));
            Console.WriteLine("Sub of float: " + mh.GetSub(70f, 20.3f));
            Console.WriteLine("Sub of decimal: " + mh.GetSub(100.5, 20.3));
            Console.WriteLine("===================================================");
            Console.WriteLine();



        }
    }
}

