using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Mammal : Animal
    {
        private string fur;
        private int pregnancy;

        public Mammal(string type, int age, string habitat, string food, string furType, int pregnancyMonths) : base(type, age, habitat, food)
        {
            Fur = furType;
            Pregnancy = pregnancyMonths;
        }

        public string Fur
        {
            get { return fur; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: тип меха не указан!");
                    fur = "неизвестно";
                }
                else
                {
                    fur = value;
                }
            }
        }

        public int Pregnancy
        {
            get { return pregnancy; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: неверная продолжительность беременности!");
                    pregnancy = 1;
                }
                else
                {
                    pregnancy = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Тип меха: {Fur}, Беременность: {Pregnancy} месяцев.");
        }
    }
}
