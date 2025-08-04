using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    delegate string BookFunctionsDelegate(Book book);
    internal class LibiraryEngine
    {
        public static void ProcessBooks(List<Book> books , BookFunctionsDelegate bookFunctionsDelegate) // Option 1 User Defined delegate
        {
            foreach (Book B in books)
            {
                // we can also make this as to string returns string
                // Call the delegate with the current book
                //string result = bookFunctionsDelegate(B);
                // Print the result
                //Console.WriteLine(result);

                Console.WriteLine(bookFunctionsDelegate(B));
            }
        }
        public static void ProcessBooksBID(List<Book> books , Func<Book,Book> fptr) // Option 2 Built In delegate
        {
            foreach (Book B in books)
            {
                // we can also make this as to string returns string
                // Call the delegate with the current book
                //string result = bookFunctionsDelegate(B);
                // Print the result
                //Console.WriteLine(result);

                Console.WriteLine(fptr(B));
            }
        }
    }
}
