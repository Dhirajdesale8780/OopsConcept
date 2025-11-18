using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance.Composition
{
    public class Author
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public char Gender { get; set; }

        public Author()
        {
            this.Name = "Dhiraj Desale";
            this.Email = "dhirajdesale8780@gmail.com";
            this.Gender = 'F';

        }
        public Author(string name, string email, char gender)
        {
            this.Name = name;
            this.Email = email;
        }
        public override string ToString()
        {
            return $"Author[ Name: {Name}, Email: {Email},char: {Gender}]";
        }
        public class Book
        {
            public string Name { get; set; }
            public Author Author { get; set; }
            public double Price { get; set; }
            public int Quantity { get; set; }

            public Book()
            {
                this.Name = "C# Programming";
                this.Author = new Author();
                this.Price = 500.0;
                this.Quantity = 1;
            }
            public Book(string name, Author author, double price, int quantity)
            {
                this.Name = name;
                this.Author = author;
                this.Price = price;
                this.Quantity = quantity;
            }
            public override string ToString()
            {
                return $"Book[ Name: {Name}, Author: {Author}, Price: {Price}, Quantity: {Quantity}]";
            }



            public class AppContaint
            {
                public static void M8()
                {
                    Author author = new Author();
                    Console.WriteLine(author);

                    Book book = new Book("Learning C#", author, 600.0, 2);
                    Console.WriteLine(book);
                }
            }
        }
    }
}