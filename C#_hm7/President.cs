using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace C__hm7
{
    public class President : Worker
    {
        public President(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Президент: {Name} — керує компанією та приймає стратегічні рішення.");
        }
    }

}
