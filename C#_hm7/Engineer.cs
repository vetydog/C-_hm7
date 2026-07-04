using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Engineer : Worker
    {
        public Engineer(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Інженер: {Name} — розробляє та підтримує технічні рішення.");
        }
    }
}
