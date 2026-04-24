using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class Teacher : Person
    {
        public Teacher(string name, int age) : base(name, age)
        { }
        

        public string Subject { get; set; }

        public override void Introduce()
        {
            Console.WriteLine($"Salam, menim adim {Name}, men {Age} yasindayam ve men {Subject} dersini kecirem.");
        }
    }
}
