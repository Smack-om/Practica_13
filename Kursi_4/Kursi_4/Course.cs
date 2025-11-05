using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursi_4
{
    internal class Course
    {
        private string title;
        private string description;
        private string author;
        private decimal price;

        public Course(string title, string description, string author, decimal price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: Название курса не указано!");
                    title = "Без названия";
                }
                else
                {
                    title = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: Описание отсутствует!");
                    description = "Описание отсутствует.";
                }
                else
                {
                    description = value;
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
                    Console.WriteLine("Ошибка: Автор не указан!");
                    author = "Неизвестно";
                }
                else
                {
                    author = value;
                }
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: Цена не может быть отрицательной!");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Название: {Title}, Описание: {description}, Автор: {Author}, Цена: {Price}.");
        }
    }
}
