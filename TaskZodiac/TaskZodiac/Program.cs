using System;

namespace TaskZodiac
{
    internal class Program
    {
        static void Main(string[] args)
        {
           User user = new User();
            Console.WriteLine("Adinizi daxil edin:");
            user.Name = Console.ReadLine();
            Console.WriteLine("Soyadinizi daxil edin:");
            user.Surname = Console.ReadLine();
            Console.WriteLine("Yashinizi daxil edin:");
            user.Age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Zodiac burcunuzu daxil edin:");
            user.Zodiac = Console.ReadLine();
            user.ShowInfo();
            user.GetRandomFeature();
        }
    }
}
