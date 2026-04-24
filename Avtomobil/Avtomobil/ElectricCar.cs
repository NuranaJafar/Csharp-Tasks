using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avtomobil
{
  public class ElectricCar : Car
        {
            private int batteryLevel;

            public ElectricCar(int initialBattery) : base(0) 
            {
                batteryLevel = Math.Max(0, initialBattery);
            }

            public void Charge(int amount)
            {
                if (amount > 0)
                {
                    batteryLevel = Math.Min(100, batteryLevel + amount);
                    Console.WriteLine($"Batareya dolduruldu. Cari faiz: {batteryLevel}%");
                }
            }

            public override void Drive(int km)
            {
                if (batteryLevel <= 0)
                {
                    Console.WriteLine("Batareya boşdur! Enerji yığın.");
                    speed = 0;
                    return;
                }

                int energyNeeded = km / 5; 
                if (batteryLevel >= energyNeeded)
                {
                    batteryLevel -= energyNeeded;
                    speed = 80;
                    Console.WriteLine($"Elektrikli maşın {km} km yol getdi. Qalan batareya: {batteryLevel}%");
                }
                else
                {
                    Console.WriteLine("Batareya kifayət etmir!");
                }
            }
        }
    }

