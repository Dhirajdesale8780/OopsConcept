using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
    public class Book
    {
        public int bookId;
        public string bookName;
        public string author;
        public string description;
        public float price;
        public void UpdatePrice(float newPrice)
        {
            price = newPrice;
        }
        public void DisplayBook()
        {
            Console.WriteLine("Book Id = " + bookId);
            Console.WriteLine("Book Name = " + bookName);
            Console.WriteLine("Author = " + author);
            Console.WriteLine("Description = " + description);
            Console.WriteLine("Price = " + price);
        }
    }
    public class AppBook
    {
        public static void M8()
        {
            Book b = new Book();
            b.bookId = 201;
            b.bookName = "To Kill a Mockingbird";
            b.author = "Harper Lee";
            b.description = "A novel about the serious issues";
            b.price = 15.99f;
            b.UpdatePrice(12.99f);
            b.DisplayBook();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Book b1 = new Book();
            b1.bookId = 202;
            b1.bookName = "1984";
            b1.author = "George Orwell";
            b1.description = "A dystopian novel set in a totalitarian society.";
            b1.price = 14.99f;
            b1.UpdatePrice(11.99f);
            b1.DisplayBook();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Book b2 = new Book();
            b2.bookId = 203;
            b2.bookName = "The Great Gatsby";
            b2.author = "F. Scott Fitzgerald";
            b2.description = "A critique of the American Dream set in the Roaring Twenties.";
            b2.price = 10.99f;
            b2.UpdatePrice(9.99f);
            b2.DisplayBook();
            Console.WriteLine("=================================================");
            Console.WriteLine();



        }
    }
}
