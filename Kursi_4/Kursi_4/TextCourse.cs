using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursi_4
{
    internal class TextCourse : Course
    {
        private int chapters;
        private int text;

        public TextCourse(string title, string description, string author, decimal price, int chaptersCount, int textVolume) : base(title, description, author, price)
        {
            Chapters = chaptersCount;
            Text = textVolume;
        }

        public int Chapters
        {
            get { return chapters; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: Недопустимое количество глав!");
                    chapters = 1;
                }
                else
                {
                    chapters = value;
                }
            }
        }

        public int Text
        {
            get { return text; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: Общий объем текста должен быть больше нуля!");
                    text = 1;
                }
                else
                {
                    text = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Количество глав: {Chapters}, Объем текста: {Text} символов.");
        }
    }
}
