using System;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Teacher teacher = new Teacher("Aytac", 22) { Subject = "Fullstack" };
            teacher.Introduce();

            Student student = new Student("Nurana", 19, 6);
            student.Introduce();
        }
    }
}
