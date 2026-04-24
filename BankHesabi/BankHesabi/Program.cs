using System;
using System.Runtime.Intrinsics.Arm;

namespace BankHesabi
{
    internal class Program
    {
        static void Main(string[] args)
        {

            BankAccount account = new BankAccount();

            Console.Write("Adınızı daxil edin: ");
            account.Ownername = Console.ReadLine();

            Console.Write("Balansı daxil edin: ");
            double Balanceq = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Withdrawi daxil edin: ");
            double wid = Convert.ToDouble(Console.ReadLine());

            account.Deposit(Balanceq);
            account.Withdraw(wid);

            account.ShowInfo();
        }


    }
    }
