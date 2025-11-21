using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._11._2025BookTask
{
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Author { get; set; }

        public Book(string title, string isbn, string author)
        {
            Title = title;
            ISBN = isbn;
            Author = author;
        }
    }
}
