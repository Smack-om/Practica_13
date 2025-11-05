using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_1
{
    internal class Director : Employee
    {
        private string department;

        public Director(string name, string post, double salary, int date, string department) : base(name, post, salary, date)
        {
            Department = department;
        }

        public string Department
        {
            get { return department; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: отдел пустой!");
                }
                else { department = value; }
            }
        }

        public void Budget()
        {
            Console.WriteLine($"{Name}, директор отдела {Department}, утверждает бюджет.");
        }
    }
}
