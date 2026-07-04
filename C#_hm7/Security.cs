using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Security : Worker
    {
        public Security(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Охоронець: {Name} — забезпечує безпеку об'єкта.");
        }
    }
    }
