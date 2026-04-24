using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management_System
{
    internal class Student : Person
    {
        public double Grade { get; set; }

        public Student(string name, int age, double grade) 
        : base(name, age) 
        {
            Grade = grade;
            
        }
        public override void Info()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Grade: {Grade}");
        }


    }
}
