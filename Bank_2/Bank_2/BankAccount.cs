using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_2
{
    internal class BankAccount
    {
        private string accountNum;
        private double balance;
        private string owner;

        public BankAccount(string accountNumber, double balance, string owner)
        {
            AccountNum = accountNumber;
            Balance = balance;
            Owner = owner;
        }

        public string AccountNum
        {
            get { return accountNum; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: номер счёта пустой!");
                    accountNum = "000000";
                }
                else { accountNum = value; }
            }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: баланс не может быть отрицательным!");
                    balance = 0;
                }
                else { balance = value; }
            }
        }

        public string Owner
        {
            get { return owner; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Ошибка: владелец не указан!");
                    owner = "Неизвестный";
                }
                else { owner = value; }
            }
        }
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Номер: {accountNum}, Баланс: {balance}, владелец: {owner}.");
        }
    }
}
