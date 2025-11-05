using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursi_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VideoCourse videoCourse = new VideoCourse("Основы программирования", "Изучаем базу", "Дмитрий Нагиев", 1000, 12, 240);
            videoCourse.ShowInfo();
            Console.WriteLine();
            TextCourse textCourse = new TextCourse("Крутой C#", "Изучаем крутой C#", "Касатов Антон", 2000, 15, 75000);
            textCourse.ShowInfo();
            Console.WriteLine();
            InteractiveCourse interactiveCourse = new InteractiveCourse("Основы Python", "Кто такой питон и с чем его едят", "Крынкин Александр", 1500, 42, "Автоматизированное");
            interactiveCourse.ShowInfo();
        }
    }
}
