using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursi_4
{
    internal class InteractiveCourse : Course
    {
        private int exercises;
        private string checker;

        public InteractiveCourse(string title, string description, string author, decimal price, int exercisesCount, string checkerSystem) : base(title, description, author, price)
        {
            Exercises = exercisesCount;
            Checker = checkerSystem;
        }

        public int Exercises
        {
            get { return exercises; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: Недопустимое количество упражнений!");
                    exercises = 1;
                }
                else
                {
                    exercises = value;
                }
            }
        }

        public string Checker
        {
            get { return checker; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: Система проверки не указана!");
                    checker = "Неизвестно";
                }
                else
                {
                    checker = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Количество упражнений: {Exercises}, Система проверки: {Checker}.");
        }
    }
}
    
