using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Reptile : Animal
    {
        private string skin;
        private double tempRange;

        public Reptile(string type, int age, string habitat, string food, string skin, double tempRange) : base(type, age, habitat, food)
        {
            Skin = skin;
            TempRange = tempRange;
        }

        public string Skin
        {
            get { return skin; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: тип кожи не указан!");
                    skin = "неизвестно";
                }
                else
                {
                    skin = value;
                }
            }
        }

        public double TempRange
        {
            get { return tempRange; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: неверная температура среды!");
                    tempRange = 1;
                }
                else
                {
                    tempRange = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Тип кожи: {Skin}, Оптимальная температура: {TempRange}°C.");
        }
    }
}
