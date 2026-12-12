using System;
using System.Collections.Generic;
using System.Text;

namespace Day01_OopPricing.Discounts
{
    public interface IDiscountStrategy {  
         string Name { get; }
        decimal CalculateDiscount(decimal subtotal);
    }

}
