using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursi_4
{
    internal class VideoCourse : Course
    {
        private int videos;
        private int duration;

        public VideoCourse(string title, string description, string author, decimal price, int videosCount, int totalDuration) : base(title, description, author, price)
        {
            Videos = videosCount;
            Duration = totalDuration;
        }

        public int Videos
        {
            get { return videos; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: Недопустимое количество видео!");
                    videos = 1;
                }
                else
                {
                    videos = value;
                }
            }
        }

        public int Duration
        {
            get { return duration; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: Общая длительность должна быть больше нуля!");
                    duration = 1;
                }
                else
                {
                    duration = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Количество видео: {Videos}, Общая длительность: {Duration} минут.");
        }
    }
}
