using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Fish : Animal
    {
        private string scalesType;
        private int maxDepth;

        public Fish(string type, int age, string habitat, string food, string scalesType, int maxDepth) : base(type, age, habitat, food)
        {
            ScalesType = scalesType;
            MaxDepth = maxDepth;
        }

        public string ScalesType
        {
            get { return scalesType; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: тип чешуи не указан!");
                    scalesType = "неизвестно";
                }
                else
                {
                    scalesType = value;
                }
            }
        }

        public int MaxDepth
        {
            get { return maxDepth; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: глубина менее 1 метра!");
                    maxDepth = 1;
                }
                else
                {
                    maxDepth = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Тип чешуи: {ScalesType}, Максимальная глубина обитания: {MaxDepth} метров.");
        }
    }
}
