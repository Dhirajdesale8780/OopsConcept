using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
    public class Art
    {
        public Art() 
        {
            Console.WriteLine("art");
        }
    }
    public class Painting:Art
    {
        public Painting() 
        {
            Console.WriteLine("painting");
        }
    }

    public class Cartoon:Painting
    {
        public Cartoon() 
        {
            Console.WriteLine("cartoon");
        }
    }

    public class AppData
    {
        public static void M2() 
        { 
           Painting ob = new Painting();
        }
    }
}
