using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class Student : Person
    {
        public int Grade { get; set; }
        
        public Student(string name, int age, int grade) : base(name, age)
        {
            Grade = grade;
        }

        public override void Introduce()
        {
            Console.WriteLine($"Salam, menim adim {Name}, men {Age} yasindayam ve men {Grade} sinifindeyem.");
        }
    }
}
