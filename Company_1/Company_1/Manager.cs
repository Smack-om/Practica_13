using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_1
{
    internal class Manager : Employee
    {
        private int teamSize;

        public Manager(string name, string post, double salary, int date, int teamSize) : base(name, post, salary, date)
        {
            TeamSize = teamSize;
        }

        public int TeamSize
        {
            get { return teamSize; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: число работников не может быть меньше 0!");
                }
                else { teamSize = value; }
            }
        }

        public void Meeting()
        {
            Console.WriteLine($"{Name} проводит собрание с {teamSize} человек.");
        }
    }
}
