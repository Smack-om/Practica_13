using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class DVD : LibraryItem
    {
        private int duration;
        private double rating;

        public DVD(string title, string author, int year, bool status, int duration, double rating) : base(title, author, year, status)
        {
            Duration = duration;
            Rating = rating;
        }
        public int Duration
        {
            get { return duration; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: указана не верная продолжительность!");
                    duration = 1;
                }
                else
                {
                    duration = value;
                }
            }
        }

        public double Rating
        {
            get { return rating; }
            set
            {
                if (value < 1 || value > 10)
                {
                    Console.WriteLine("Ошибка: указан не верный рейтинг!");
                    rating = 1;
                }
                else
                {
                    rating = value;
                }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Продолжительность: {duration} минуты, Рейтинг: {rating}.");
        }
    }
}
