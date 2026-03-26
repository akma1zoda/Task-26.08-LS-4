using System;

namespace MainApp;

public abstract class Order
{
    public int OrderNumber { get; set; }
    public List<Product> products { get; set; } = [];
    public abstract decimal CalculateTotal();
    public decimal Total { get; set; }
    public virtual decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            return total - (total * 0.10m);
        }
        else
        {
            return total;
        }
    }
    public void PrintOrderInfo()
    {
        Console.WriteLine($"{OrderNumber} {Total}");
    }
}
