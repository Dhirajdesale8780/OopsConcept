using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
    class Room
    {
        public int roomNo;
        public string roomType;
        public float roomArea;
        public int price;

        public void DiscountPrice(int discount)
        {
            price -= (price * discount / 100);
        }
        public void DisplayRoom()
        {
            Console.WriteLine("Room No = " + roomNo);
            Console.WriteLine("Room Type = " + roomType);
            Console.WriteLine("Room Area = " + roomArea);
            Console.WriteLine("Room Price = " + price);
        }

    }

    
    class AppRoom
    {
        public static void M3()
        {
            Room r = new Room();
            r.roomNo = 201;
            r.roomType = "Deluxe";
            r.roomArea = 350.5f;
            r.price = 5000;
            r.DiscountPrice(10);
            r.DisplayRoom();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Room r1 = new Room();
            r1.roomNo = 202;
            r1.roomType = "Suite";
            r1.roomArea = 500.0f;
            r1.price = 8000;
            r1.DiscountPrice(15);
            r1.DisplayRoom();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Room r2 = new Room();
            r2.roomNo = 203;
            r2.roomType = "Standard";
            r2.roomArea = 250.0f;
            r2.price = 3000;
            r2.DiscountPrice(5);
            r2.DisplayRoom();
            Console.WriteLine("=================================================");
            Console.WriteLine();

        }
    }
}
