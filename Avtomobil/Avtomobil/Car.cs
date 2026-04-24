using System;

public class Car
{
    protected int speed;
    protected int fuelLevel;

    public Car(int initialFuel)
    {
        fuelLevel = Math.Max(0, initialFuel);
        speed = 0;
    }

    public virtual void AddFuel(int amount)
    {
        if (amount > 0)
        {
            fuelLevel += amount;
            Console.WriteLine($"{amount} litr yanacaq əlavə edildi. Cari yanacaq: {fuelLevel}");
        }
    }

    public virtual void Drive(int km)
    {
        if (fuelLevel <= 0)
        {
            Console.WriteLine("Yanacaq bitib! Hərəkət etmək mümkün deyil.");
            speed = 0;
            return;
        }

        int requiredFuel = km / 10;
        if (fuelLevel >= requiredFuel)
        {
            fuelLevel -= requiredFuel;
            speed = 60; 
            Console.WriteLine($"{km} km yol gedildi. Qalan yanacaq: {fuelLevel}");
        }
        else
        {
            Console.WriteLine("Kifayət qədər yanacaq yoxdur!");
        }
    }
}