using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Microwave : Device
    {
        public Microwave(string name, string description)
            : base(name, description, "Біп-біп! Розігрів завершено.")
        {
        }
    }
}
