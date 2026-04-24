using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserMenegementSystem
{
    internal class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        private int Age
        {
            get
            {
                return Age;
            }; set
            {
                if (value >= 0 && value <= 120)
                {
                    Age = value;

                }
                ;
            }


        }
    }
}
