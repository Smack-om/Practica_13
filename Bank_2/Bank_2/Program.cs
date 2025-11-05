using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckingAccount checking = new CheckingAccount("123456", 20000, "Николай Анисимов", 5000);
            checking.ShowInfo();
            Console.WriteLine();
            SavingsAccount savings = new SavingsAccount("789012", 100000, "Анна Смирнова", 0.05);
            savings.ShowInfo();
            Console.WriteLine();
            CreditAccount credit = new CreditAccount("942378", 42000, "Касатов Антон", 50000, 24);
            credit.ShowInfo();
            Console.WriteLine();
        }
    }
}
