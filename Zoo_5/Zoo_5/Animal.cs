using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Animal
    {
        private string type;
        private int age;
        private string habitat;
        private string food;

        public Animal(string type, int age, string habitat, string food)
        {
            Type = type;
            Age = age;
            Habitat = habitat;
            Food = food;
        }

        public string Type
        {
            get { return type; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: вид животного не указан!");
                    type = "неизвестно";
                }
                else
                {
                    type = value;
                }
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 1)
                {
                    Console.WriteLine("Ошибка: возраст меньше единицы!");
                    age = 1;
                }
                else
                {
                    age = value;
                }
            }
        }

        public string Habitat
        {
            get { return habitat; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: среда обитания не указана!");
                    habitat = "неизвестно";
                }
                else
                {
                    habitat = value;
                }
            }
        }

        public string Food
        {
            get { return food; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: рацион питания не указан!");
                    food = "неизвестно";
                }
                else
                {
                    food = value;
                }
            }
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Вид: {Type}, Возраст: {Age} лет, Среда обитания: {Habitat}, Рацион: {Food}");
        }
    }
}
