using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Piano : Instrument
    {
        public override string Name { get; set; }

        public override void Play()
        {
            Console.WriteLine("Piano is playing melody.");
        }
        public void Tune()
        {
            Console.WriteLine("Piano is being tuned.");
        }
    }
}
