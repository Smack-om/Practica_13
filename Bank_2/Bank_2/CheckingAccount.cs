using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bank_2
{
    internal class CheckingAccount : BankAccount
    {
        private double overdraftLimit;

        public CheckingAccount(string accountNumber, double balance, string owner, double overdraftLimit) : base(accountNumber, balance, owner)
        {
            OverdraftLimit = overdraftLimit;
        }

        public double OverdraftLimit
        {
            get { return overdraftLimit; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: лимит овердрафта не может быть отрицательным!");
                    overdraftLimit = 0;
                }
                else { overdraftLimit = value; }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Овердрафт: {overdraftLimit}.");
        }
    }
}
