using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Guitar : Instrument
    {
        public override string Name { get; set; }

        public override void Play()
        {
            Console.WriteLine("Guitar is playing chords");
        }
        public void Tune()
        {
            Console.WriteLine("Guitar is being tuned.");
        }




    }
    }
