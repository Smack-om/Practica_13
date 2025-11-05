using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Bird : Animal
    {
        private double wingSpan;
        private string nestType;

        public Bird(string type, int age, string habitat, string food, double wingSpan, string nestType) : base(type, age, habitat, food)
        {
            WingSpan = wingSpan;
            NestType = nestType;
        }

        public double WingSpan
        {
            get { return wingSpan; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: неверный размах крыльев!");
                    wingSpan = 1;
                }
                else
                {
                    wingSpan = value;
                }
            }
        }

        public string NestType
        {
            get { return nestType; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: тип гнездования не указан!");
                    nestType = "неизвестно";
                }
                else
                {
                    nestType = value;
                }
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Размах крыльев: {WingSpan} см., Тип гнездования: {NestType}.");
        }
    }
}
