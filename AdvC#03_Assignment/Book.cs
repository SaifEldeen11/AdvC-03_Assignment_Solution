using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    public delegate string TitleDelegate(); // a. User Defined Delegate
    internal class Book
    {

        public string Title { get; set; }
        public string[] Author { get; set; }
        public string  ISBN { get; set; }
        public DateTime PublicationDateTime { get; set; }
        public decimal Price { get; set; }
        public Book(string title, string[] author, string iSBN, DateTime publicationDateTime, decimal price)
        {
            Title = title ?? string.Empty;
            Author = author;
            ISBN = iSBN  ?? string.Empty;
            PublicationDateTime = publicationDateTime;
            Price = price;
        }
        // Constructor with title, ISBN, and price only (default author and date)
        public Book(string title, string iSBN, decimal price)
            : this(title, new string[] { "Unknown" }, iSBN, DateTime.Now, price)
        {
        }
        public Book()
        : this("Untitled", new string[] { "Unknown" }, "N/A", DateTime.Now, 0.0m)
        {
        }
        public override string ToString()
        {
            return $"Title: {Title}, Authors: {string.Join(", ", Author)}, ISBN: {ISBN}, Publication Date: {PublicationDateTime.ToShortDateString()}, Price: {Price:C}";
        }



    }
}
