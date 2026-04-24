using System;
using System.Collections.Generic;

namespace TaskObject
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>();

            Console.Write("Neçə nəfər daxil edəcəksən: ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count))
            {
                Console.Write("Düzgün ədəd daxil edin: ");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n{i + 1}-ci şəxs:");

                Console.Write("Ad: ");
                string name = Console.ReadLine();

                Console.Write("Yaş: ");
                int age;
                while (!int.TryParse(Console.ReadLine(), out age))
                {
                    Console.Write("Düzgün yaş daxil edin: ");
                }

                people.Add(new Person(name, age));
            }

            Console.WriteLine("\n--- Siyahı ---");

            foreach (Person p in people)
            {
                Console.WriteLine($"Ad: {p.Name}, Yaş: {p.Age}");
            }
        }
    }
}