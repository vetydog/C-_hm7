using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Course
    {
        public string Name { get; set; }
        public int Duration { get; set; }

        public Course(string name, int duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Курс: {Name}, Тривалість: {Duration} год.";
        }
    }
}
