using System;
using System.Collections.Generic;
using System.Text;

using Day01_OopPricing;

namespace Day01_OopPricing.Taxes;

public class StandardTaxStrategy : ITaxStrategy
{
    private readonly decimal _taxRate;

    public StandardTaxStrategy(decimal taxRate = 0.10m)
    {
        if (taxRate < 0m || taxRate > 1m)
            throw new ArgumentOutOfRangeException(nameof(taxRate), "Tax rate must be between 0 and 1.");

        _taxRate = taxRate;
    }

    public string Name => $"Standard Tax ({_taxRate * 100:0.#}%)";

    public decimal CalculateTax(decimal taxableAmount, IReadOnlyList<Product> items)
    {
        if (taxableAmount <= 0m)
            return 0m;

        return taxableAmount * _taxRate;
    }
}