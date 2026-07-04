using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public abstract class Worker
    {
        public string Name { get; set; }

        public Worker(string name)
        {
            Name = name;
        }

        public abstract void Print();
    }
}
