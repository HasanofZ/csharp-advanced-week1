using System;
using System.Collections.Generic;
using System.Text;

using Day01_OopPricing; 

namespace Day01_OopPricing.Taxes;

public class CategoryTaxStrategy : ITaxStrategy
{
    private readonly decimal _defaultRate;
    private readonly Dictionary<string, decimal> _categoryRates;

    public CategoryTaxStrategy(decimal defaultRate = 0.10m)
    {
        _defaultRate = defaultRate;
        _categoryRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "Books", 0.00m },       
            { "Electronics", 0.15m } ,
            { "Food", 0.05m }        
        };
    }

    public string Name => "Category-Based Tax";

    public decimal CalculateTax(decimal taxableAmount, IReadOnlyList<Product> items)
    {
        if (taxableAmount <= 0m || items.Count == 0)
            return 0m;

        decimal subtotal = items.Sum(p => p.Price);
        if (subtotal <= 0m)
            return 0m;

        // here we calculate the tax based on the category of each product and its share of the subtotal
        decimal totalTax = 0m;

        foreach (var item in items)
        {
            decimal itemShareRatio = item.Price / subtotal;
            decimal itemTaxableAmount = taxableAmount * itemShareRatio;

            decimal rate = _categoryRates.TryGetValue(item.Category, out var customRate)
                ? customRate
                : _defaultRate;

            totalTax += itemTaxableAmount * rate;
        }

        return totalTax;
    }
}
