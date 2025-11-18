using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_5
{
    public class Book
    {
        public string title { get; }
        public string author { get; }
        public double price { get; }

        public Book(string title, string author, double price)
        {
            this.title = title;
            this.author = author;
            this.price = price;
        }

        // Manual "with" method
        public Book With(string title = null, string author = null, double? price = null)
        {
            return new Book(
                title ?? this.title,
                author ?? this.author,
                price ?? this.price
            );
        }

        // Manual deconstruct
        public void Deconstruct(out string title, out string author, out double price)
        {
            title = this.title;
            author = this.author;
            price = this.price;
        }
    }

}
