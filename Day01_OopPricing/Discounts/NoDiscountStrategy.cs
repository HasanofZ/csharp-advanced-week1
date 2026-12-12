using System;
using System.Collections.Generic;
using System.Text;

namespace Day01_OopPricing.Discounts;

public class NoDiscountStrategy : IDiscountStrategy
{
    public string Name => "No Discount";

    public decimal CalculateDiscount(decimal subtotal)
    {
        return 0m;
    }
}