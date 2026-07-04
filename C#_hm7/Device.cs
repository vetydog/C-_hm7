using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Device
    {
        protected string Name;
        protected string Description;
        protected string SoundText;

        public Device(string name, string description, string soundText)
        {
            Name = name;
            Description = description;
            SoundText = soundText;
        }

        public virtual void Sound()
        {
            Console.WriteLine(SoundText);
        }

        public virtual void Show()
        {
            Console.WriteLine($"Пристрій: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Опис: {Description}");
        }
    }
}
