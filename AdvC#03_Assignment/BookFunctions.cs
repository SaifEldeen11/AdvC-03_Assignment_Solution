using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    internal class BookFunctions
    {
        public static string GetTitle(Book book)
        {
            return book.Title;
        }
        public static string GetAuthor(Book book)
        {
            return string.Join(", ", book.Author);
        }
        public static string GetPrice(Book book)
        {
            return book.Price.ToString("C");
        }
        // c. Anyoumous Function ISBM
        public static Func<Book, string> GetISBN = delegate (Book book) { return $"ISBN:{book.ISBN}"; };
        //public static Action<Book> GetISBN = delegate (Book book) { Console.WriteLine($"ISBN:{book.ISBN}"); };

        // d. Lambda expression that returns a Func<string>
        public static Func<Book, string> GetPublicationDate = (Book book) => { return $"Publication Date : {book.PublicationDateTime}"; };



    }
}
