using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class OnlineCourse : Course
    {
        public string Platform { get; set; }

        public OnlineCourse(string name, int duration, string platform)
            : base(name, duration)
        {
            Platform = platform;
        }

        public override string ToString()
        {
            return $"Онлайн-курс: {Name}, Тривалість: {Duration} год., Платформа: {Platform}";
        }
    }
}
