using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Money
    {
        public int Whole { get; protected set; }
        public int Fractional { get; protected set; }

        public Money(int whole = 0, int fractional = 0)
        {
            SetMoney(whole, fractional);
        }

        public void SetMoney(int whole, int fractional)
        {
            whole += fractional / 100;
            fractional = fractional % 100;

            Whole = whole;
            Fractional = fractional;
        }

        public void Display()
        {
            Console.WriteLine($"{Whole}.{Fractional:D2}");
        }

        public double ToDouble()
        {
            return Whole + Fractional / 100.0;
        }

        public void Reduce(double amount)
        {
            double total = ToDouble() - amount;

            if (total < 0)
                total = 0;

            int whole = (int)total;
            int fractional = (int)Math.Round((total - whole) * 100);

            SetMoney(whole, fractional);
        }
    }
}
