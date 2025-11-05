using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Library_3
{
    internal class Magazine : LibraryItem
    {
        private int num;
        private int period;

        public Magazine(string title, string author, int year, bool status, int num, int period) : base(title, author, year, status)
        {
            Num = num;
            Period = period;
        }

        public int Num
        {
            get { return num; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: указано неверный номер!");
                    num = 1;
                }
                else
                {
                    num = value;
                }
            }
        }
        public int Period
        {
            get { return period; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: указана неверная периодичность!");
                    period = 1;
                }
                else
                {
                    period = value;
                }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Номер выпуска: {num}, Периодичность: {period} выпусков в месяц.");
        }
    }
}
