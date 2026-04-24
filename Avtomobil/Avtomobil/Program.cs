
using System;

namespace Avtomobil
{
    class Program
    {
        static void Main()
        {
            SportCar myFerrari = new SportCar("Ferrari F40", 50);
            myFerrari.Drive(100);
            myFerrari.ShowStatus();

            Console.WriteLine();

            ElectricCar myTesla = new ElectricCar(80);
            myTesla.Drive(50);
            myTesla.Charge(20);
        }
    }
}
