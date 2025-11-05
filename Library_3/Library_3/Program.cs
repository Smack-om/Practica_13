using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("Былины Суздаля", "Касатов Антон", 2007, true, 402, 123456);
            book.ShowInfo();
            Console.WriteLine();
            Magazine magazine = new Magazine("Кроссворды", "Иванов Пётр", 2024, true, 7, 1);
            magazine.ShowInfo();
            Console.WriteLine();
            DVD dvd = new DVD("Мопсы 2: Возвращение", "Smack Studios", 2001, false, 125, 9.8);
            dvd.ShowInfo();
            Console.WriteLine();
            Audiobook audiobook = new Audiobook("Колобок", "Назаров Сергей", 2025, true, 42, "Нагиев");
            audiobook.ShowInfo();
        }
    }
}
