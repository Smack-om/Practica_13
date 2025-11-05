using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_2
{
    internal class SavingsAccount : BankAccount
    {
        private double stavka;

        public SavingsAccount(string accountNumber, double balance, string owner, double stavka) : base(accountNumber, balance, owner)
        {
            Stavka = stavka;
        }

        public double Stavka
        {
            get { return stavka; }
            set
            {
                if (value < 0 || value > 1)
                {
                    Console.WriteLine("Ошибка: ставка процента должна быть от 0 до 1!");
                    stavka = 0;
                }
                else { stavka = value; }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Процентная ставка: {stavka}.");
        }
    }
}
