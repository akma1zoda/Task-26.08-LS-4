using System;
using System.Security.Cryptography.X509Certificates;

namespace MainApp;

public class StoreOrder : Order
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
}
