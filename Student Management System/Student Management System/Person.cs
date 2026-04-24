using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management_System
{
    internal class Person
    {
        public string Name { get; set; }
        private int _age;

        public int Age
        {
            get => _age;
            set
            {
                if (value >= 0 && value <= 120)
                    _age = value;
                else
                    _age = 18; 
            }
        }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual void Info()
        {
            Console.WriteLine($"Ad: {Name}, Yaş: {Age}");
        }
    }

}

