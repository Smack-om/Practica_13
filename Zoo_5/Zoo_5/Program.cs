using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mammal pug = new Mammal("Мопс", 5, "Квартира", "Орешки Big Bob", "Бежевый мягкий мех", 2);
            pug.ShowInfo();
            Console.WriteLine();
            Bird parrot = new Bird("Попугай", 3, "Дождевые леса", "Семена растений", 30.5, "Деревянные гнезда");
            parrot.ShowInfo();
            Console.WriteLine();
            Reptile snake = new Reptile("Змея", 12, "Степи", "Мыши", "Чешуйчатая кожа", 25);
            snake.ShowInfo();
            Console.WriteLine();
            Fish shark = new Fish("Акула", 20, "Открытый океан", "Рыба", "Крупная зубчатая чешуя", 1000);
            shark.ShowInfo();
        }
    }
}
