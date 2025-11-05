using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class Book : LibraryItem
    {
        private int pages;
        private int isbn;

        public Book(string title, string author, int year, bool status, int pages, int isbn) : base(title, author, year, status)
        {
            Pages = pages;
            this.isbn = isbn;
        }

        public int Pages
        {
            get { return pages; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: указано неверное количество страниц!");
                    pages = 1;
                } else
                {
                    pages = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo(); 
            Console.WriteLine($"Количество страниц: {pages}, ISBN: {isbn}.");
        }
    }
}
