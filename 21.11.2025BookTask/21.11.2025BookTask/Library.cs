using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._11._2025BookTask
{
    public class Library
    {
        private Dictionary<string, Book> allBooks;
        private HashSet<string> borrowedBooks;

        public Library()
        {
            allBooks = new Dictionary<string, Book>();
            borrowedBooks = new HashSet<string>();
        }

        public void AddBook(Book book)
        {
            if (!allBooks.ContainsKey(book.ISBN))
            {
                allBooks.Add(book.ISBN, book);
            }
            else
            {
                Console.WriteLine("Bu kitab artiq movcuddur.");
            }
        }

        public string FindBookByISBN(string isbn)
        {
            if (allBooks.ContainsKey(isbn))
            {
                return $"Title: {allBooks[isbn].Title}, Author: {allBooks[isbn].Author}, ISBN: {allBooks[isbn].ISBN}";
            }
            else
            {
                return "Kitab tapilmadi.";
            }
        }

        public void BorrowBook(string isbn)
        {
            if (allBooks.ContainsKey(isbn))
            {
                if (!borrowedBooks.Contains(isbn))
                {
                    borrowedBooks.Add(isbn);
                    Console.WriteLine("Kitab ugurla verildi.");
                }
                else
                {
                    Console.WriteLine("Kitab artiq verilib.");
                }
            }
            else
            {
                Console.WriteLine("Kitab tapilmadi.");
            }
        }

        public void ReturnBook(string isbn)
        {
            if (allBooks.ContainsKey(isbn))
            {
                if (borrowedBooks.Contains(isbn))
                {
                    borrowedBooks.Remove(isbn);
                    Console.WriteLine("Kitab ugurla qaytarildi.");
                }
                else
                {
                    Console.WriteLine("Bu kitab verilmeyib.");
                }
            }
            else
            {
                Console.WriteLine("Kitab tapilmadi.");
            }
        }
    }
}
