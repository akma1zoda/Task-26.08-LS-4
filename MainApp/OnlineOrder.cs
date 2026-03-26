using System;
namespace MainApp;

public class OnlineOrder : Order
{
    public override decimal CalculateTotal()
    {
        decimal Summa = 0;
        foreach (var i in products)
        {
            Summa += i.Price * i.Quantity;
        } 
        var discount = ApplyDiscount(Summa);
        Total = discount;
        return discount;
    }
    public override decimal ApplyDiscount(decimal total)
    {
        if(total >= 100)
        {
            var natija = total - (total * 0.15m);
            natija += 5;
            return natija;
        }
        else
        {
            return total;
        }
    }
}
