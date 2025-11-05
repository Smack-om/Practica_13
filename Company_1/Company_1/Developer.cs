using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company_1
{
    internal class Developer : Employee
    {
        private string language;

        public Developer(string name, string post, double salary, int date, string language) : base (name, post, salary, date)
        {
            Language = language;
        }

        public string Language
        {
            get { return language; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: язык программирования пустой!");
                }
                else { language = value; }
            }
        }

        public void WriteCode()
        {
            Console.WriteLine($"{Name} пишет код на {language}.");
        }
    }
}
