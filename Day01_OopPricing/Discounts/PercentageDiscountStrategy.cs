using System;
using System.Collections.Generic;
using System.Text;

namespace Day01_OopPricing.Discounts
{
   public class PercentageDiscountStrategy : IDiscountStrategy
    {
        private readonly decimal _percentage;
        public PercentageDiscountStrategy(decimal percentage) {
            if (percentage < 0 || percentage > 1)
                throw new Exception("Percentage must be between 0 and 1");     

            _percentage = percentage;
        }
        public string Name => "Percentage Discount";
        public decimal CalculateDiscount(decimal price) {
            
            return price * _percentage;
        }
        
    }
}
