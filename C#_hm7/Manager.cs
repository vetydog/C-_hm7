using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Manager : Worker
    {
        public Manager(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Менеджер: {Name} — координує роботу відділу.");
        }
    }
}
