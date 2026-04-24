using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskZodiac
{
    internal class Person
    {
        public string Name;
        public string Surname;
        public int Age;

        
            
        
        public void ShowInfo()
        {
            Console.WriteLine("Melumatlar");
            Console.WriteLine($"Name: {Name}\nSurname: {Surname}\nAge: {Age}");
        }
        

    }
}
