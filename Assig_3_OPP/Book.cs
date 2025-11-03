using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assig_3_OPP
{
    internal class Book
    {
        public string title { get; set; }
        public string author { get; set; }
        public string isbn { get; set; }

        public Book(string title, string author, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {title}, Author: {author}, ISBN: {isbn}");
        }
    }
}
