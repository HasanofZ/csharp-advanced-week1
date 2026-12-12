using System;
using System.Collections.Generic;
using System.Text;

namespace Day01_OopPricing.Discounts;

public class FixedAmountDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _amount;

    public FixedAmountDiscountStrategy(decimal amount)
    {
        if (amount < 0m)
            throw new Exception("Discount amount cannot be negative.");

        _amount = amount;
    }

    public string Name => $"Fixed ${_amount:0.##} Discount";

    public decimal CalculateDiscount(decimal subtotal)
    {
        
        return Math.Min(_amount, subtotal);
    }
}