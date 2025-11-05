using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class LibraryItem
    {
        private string title;
        private string author;
        private int year;
        private bool status;

        public LibraryItem(string title, string author, int year, bool status)
        {
            Title = title;
            Author = author;
            Year = year;
            this.status = status;
        }

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: название не указано!");
                    title = "Неизвестно";
                }
                else
                {
                    title = value;
                }
            }
        }

        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: автор не указан!");
                    author = "Неизвестно";
                }
                else
                {
                    author = value;
                }
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value < 2000 || value > 2025)
                {
                    Console.WriteLine("Ошибка: указан неверный год!");
                    year = 2000;
                }
                else
                {
                    year = value;
                }
            }
        }

        public bool Status
        { 
            get { return status;  }
            set { status = value; }
        }
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Название: {Title}, Автор: {Author}, Год издания: {Year}, Статус: {(Status ? "доступна" : "недоступна")}");
        }
    }
}
