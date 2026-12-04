using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var book = new LibraryBook("Le Petit Prince", "Antoine de Saint-Exupéry");

            Console.WriteLine($"{book.Title} — {book.Author}");
            Console.WriteLine($"Initially borrowed: {book.IsBorrowed}");
            Console.WriteLine($"Borrow accepted: {book.Borrow()}");
            Console.WriteLine($"Borrowed after checkout: {book.IsBorrowed}");
            Console.WriteLine($"Second borrow accepted: {book.Borrow()}");
            Console.WriteLine($"Return accepted: {book.Return()}");
            Console.WriteLine($"Borrowed after return: {book.IsBorrowed}");
            Console.WriteLine($"Second return accepted: {book.Return()}");
        }
    }
}
