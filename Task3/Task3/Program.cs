using System;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Guitar guitar = new Guitar();
            guitar.ShowInfo();
            guitar.Play();
            guitar.Tune();

            Piano piano = new Piano();
            piano.ShowInfo();
            piano.Play();
            piano.Tune();
        }
    }
}
