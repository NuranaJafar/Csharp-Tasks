using System;
using System.Collections.Generic;
using System.Linq;

namespace Student_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            Console.WriteLine("Nece telebe daxil edeceksiz? ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n{i + 1}. Telebenin melumatları:");
                Console.Write("Ad: ");
                string name = Console.ReadLine();

                Console.Write("Yaş: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Bal (Grade): ");
                double grade = double.Parse(Console.ReadLine());

                students.Add(new Student(name, age, grade)); 
            }
            ;
            Console.WriteLine("\n--- Bütün Telebelerin Siyahısı ---");
            foreach (var student in students)
            {
                student.Info();
            }
        }
    }
    }
   

