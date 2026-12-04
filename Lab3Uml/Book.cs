using System;

namespace Lab3Uml
{
    internal class Book
    {
        // Propriétés
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public bool IsBorrowed { get; private set; }

        // Constructeur
        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
            IsBorrowed = false;
        }

        // Méthodes
        public void Borrow()
        {
            if (IsBorrowed)
            {
                Console.WriteLine($"'{Title}' is already borrowed.");
            }
            else
            {
                IsBorrowed = true;
                Console.WriteLine($"You borrowed '{Title}'.");
            }
        }

        public void Return()
        {
            IsBorrowed = false;
            Console.WriteLine($"'{Title}' has been returned.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"{Title} by {Author} ({Pages} pages) - Borrowed: {IsBorrowed}");
        }
    }
}