using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class Audiobook : LibraryItem
    {
        private int time;
        private string dictor;

        public Audiobook(string title, string author, int year, bool status, int time, string dictor) : base(title, author, year, status)
        {
            Time = time;
            Dictor = dictor;
        }
        public int Time
        {
            get { return time; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: указана не верная продолжительность!");
                    time = 1;
                }
                else
                {
                    time = value;
                }
            }
        }

        public string Dictor
        {
            get { return dictor; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: диктор не указан!");
                    dictor = "Неизвестный";
                }
                else
                {
                    dictor = value;
                }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Продолжительность: {time} минуты, Диктор: {dictor}.");
        }
    }
}
