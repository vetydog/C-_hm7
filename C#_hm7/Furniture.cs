
using System;

public class Furniture : Product2
{
    public Furniture(string name, double price)
        : base(name, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.20;
    }
}
