using System;

public class SportCar : Car
{
    public string Model { get; set; }

    public SportCar(string model, int initialFuel) : base(initialFuel)
    {
        Model = model;
    }

    
    public override void Drive(int km)
    {
        if (fuelLevel > 0)
        {
            speed = 120; 
            base.Drive(km);
        }
        else
        {
            Console.WriteLine($"{Model}: Yanacaq yoxdur!");
        }
    }

    public void ShowStatus()
    {
        
        Console.WriteLine($"Sürət: {speed} km/saat");
        Console.WriteLine($"Yanacaq: {fuelLevel} litr");
       
    }
}