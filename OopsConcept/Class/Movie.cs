using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Class
{
   public class Movie
    {
        public int movieId;
        public string movieName;
        public string actor;
        public string discription;
        public float rating;
        public void UpdateRating(float newRating)
        {
            rating = newRating;
        }
        public void DisplayMovie() 
        {
            Console.WriteLine("Movie Id = " + movieId);
            Console.WriteLine("Movie Name = " + movieName);
            Console.WriteLine("Actor = " + actor);
            Console.WriteLine("Discription = " + discription);
            Console.WriteLine("Rating = " + rating);
        }
    }
    public class AppMovie
    {
        public static void M7()
        {
            Movie m = new Movie();
            m.movieId = 101;
            m.movieName = "Titanic";
            m.actor = "Leonardo DiCaprio";
            m.discription = "A love story set against the backdrop of the ill-fated Titanic voyage.";
            m.rating = 8.5f;
            m.UpdateRating(9.0f);
            m.DisplayMovie();
            Console.WriteLine("=================================================");
            Console.WriteLine();

           Movie m1 = new Movie();
            m1.movieId = 102;
            m1.movieName = "Inception";
            m1.actor = "Leonardo DiCaprio";
            m1.discription = "A mind-bending thriller about dream invasion and manipulation.";
            m1.rating = 9.0f;
            m1.UpdateRating(9.2f);
            m1.DisplayMovie();
            Console.WriteLine("=================================================");
            Console.WriteLine();

            Movie m2 = new Movie();
            m2.movieId = 103;
            m2.movieName = "The Dark Knight";
            m2.actor = "Christian Bale";
            m2.discription = "A gritty superhero film featuring Batman's battle against the Joker.";
            m2.rating = 9.1f;
            m2.UpdateRating(9.3f);
            m2.DisplayMovie();
            Console.WriteLine("=================================================");
            Console.WriteLine();


        }
    }
}
