using System;
using System.Collections.Generic;
using System.Text;

namespace C__hm7
{
    public class Product : Money
    {
        public string Name { get; set; }

        public Product(string name, int whole, int fractional)
            : base(whole, fractional)
        {
            Name = name;
        }

        public void Discount(double amount)
        {
            Reduce(amount);
        }

        public void Show()
        {
            Console.WriteLine($"Товар: {Name}");
            Console.Write("Ціна: ");
            Display();
        }
    }
}
