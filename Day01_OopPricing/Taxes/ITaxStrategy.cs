using System;
using System.Collections.Generic;
using System.Text;

using Day01_OopPricing;

namespace Day01_OopPricing.Taxes;

public interface ITaxStrategy
{
    string Name { get; }
    decimal CalculateTax(decimal taxableAmount, IReadOnlyList<Product> items);
}