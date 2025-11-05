using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager pavel = new Manager("Павел", "Менеджер отдела", 420000, 2021, 42);
            pavel.Meeting();
            Developer sergey = new Developer("Сергей", "Разработчик", 500000, 2023, "C#");
            sergey.WriteCode();
            Director max = new Director("Макс", "Директор", 700000, 2019, "кабинет");
            max.Budget();
        }
    }
}
