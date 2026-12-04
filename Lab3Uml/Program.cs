using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book myBook = new Book("The Hobbit", "J.R.R. Tolkien", 310);

            myBook.DisplayInfo();
            myBook.Borrow();
            myBook.Borrow();
            myBook.Return();
            myBook.DisplayInfo();
        }
    }
}