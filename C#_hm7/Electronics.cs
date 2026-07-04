
using System;

public class Electronics : Product2
{
    public Electronics(string name, double price)
        : base(name, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.10;
    }
}
