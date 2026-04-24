using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal abstract class Instrument
    {
        public abstract string Name { get; set; }

        public abstract void Play();
        public void ShowInfo()
        {

        }

        
    }
}
