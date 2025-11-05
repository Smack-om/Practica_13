using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Company_1
{
    internal class Employee
    {
        private string name;
        private string post;
        private double salary;
        private int date;

        public Employee(string name, string post, double salary, int date)
        {
            Name = name;
            Post = post;
            Salary = salary;
            this.date = date;
        }

        public string Name
        {
            get { return name; }
            set { if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: имя пустое!");
                } else { name = value; }
            }
        }

        public string Post
        {
            get { return post; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: должность пустая!");
                }
                else { post = value; }
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: зарплата не может быть отрицательной!");
                }
                else { salary = value; }
            }
        }
    }
}
