
using System;

public abstract class Product2
{
    public string Name { get; set; }
    public double Price { get; set; }

    public Product2(string name, double price)
    {
        Name = name;
        Price = price;
    }

    public abstract double CalculateDiscount();

    public void Print()
    {
        Console.WriteLine($"Товар: {Name}");
        Console.WriteLine($"Ціна: {Price}");
        Console.WriteLine($"Знижка: {CalculateDiscount()}");
        Console.WriteLine($"Ціна зі знижкою: {Price - CalculateDiscount()}");
        Console.WriteLine("-------------------");
    }
}
