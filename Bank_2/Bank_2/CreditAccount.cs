using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_2
{
    internal class CreditAccount : BankAccount
    {
        private double creditLimit;
        private int monthPay;

        public CreditAccount(string accountNumber, double balance, string owner, double creditLimit, int monthPay) : base(accountNumber, balance, owner)
        {
            CreditLimit = creditLimit;
            MonthPay = monthPay;
        }

        public double CreditLimit
        {
            get { return creditLimit; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: кредитный лимит не может быть отрицательным!");
                }
                else { creditLimit = value; }
            }
        }

        public int MonthPay
        {
            get { return monthPay; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Ошибка: срок выплаты должен быть больше нуля месяцев!");
                    monthPay = 1;
                }
                else { monthPay = value; }
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Кредитный лимит: {creditLimit}, срок погашения: {monthPay}.");
        }
    }
}
