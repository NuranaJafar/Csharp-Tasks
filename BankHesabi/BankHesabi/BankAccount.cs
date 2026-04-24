using System;

namespace BankHesabi
{
    internal class BankAccount
    {
        public string Ownername { get; set; }

       
        private double balance;

        public double Balance
        {
            get { return balance; }
            private set { balance = value; }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Yanlış mebleğ daxil etdiniz");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Balans kifayet deyil");
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Ad: {Ownername}");
            Console.WriteLine($"Balans: {Balance}");
            
        }
    }
}