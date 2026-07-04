using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Kettle : Device
    {
        public Kettle(string name, string description)
            : base(name, description, "Ш-ш-ш... кипить вода!")
        {
        }
    }
}
