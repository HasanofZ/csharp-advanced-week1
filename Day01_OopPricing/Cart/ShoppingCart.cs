using Day01_OopPricing.Discounts;
using Day01_OopPricing.Taxes;

namespace Day01_OopPricing.Cart;

public class ShoppingCart
{
    private readonly List<Product> _items = new(); //to store the products added to the cart
    private IDiscountStrategy _discountStrategy; // to store the current discount strategy
    private ITaxStrategy _taxStrategy; // to store the current tax strategy

    public IReadOnlyList<Product> Items => _items.AsReadOnly(); // to expose the items in the cart as a read-only list

    // shortly,this function is to initialize the shopping cart with a discount strategy and a tax strategy. It ensures that both strategies are provided and not null, throwing an exception if either is missing. This allows the shopping cart to calculate discounts and taxes based on the specified strategies.
    public ShoppingCart(IDiscountStrategy discountStrategy, ITaxStrategy taxStrategy)
    {
        _discountStrategy = discountStrategy ?? throw new ArgumentNullException(nameof(discountStrategy));
        _taxStrategy = taxStrategy ?? throw new ArgumentNullException(nameof(taxStrategy));
    }
    // this function is to add a product to the shopping cart. It checks if the provided product is not null and then adds it to the internal list of items in the cart.
    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _items.Add(product);
    }

    public void SetDiscountStrategy(IDiscountStrategy discountStrategy)
    {
        _discountStrategy = discountStrategy ?? throw new ArgumentNullException(nameof(discountStrategy));
    }

    public void SetTaxStrategy(ITaxStrategy taxStrategy)
    {
        _taxStrategy = taxStrategy ?? throw new ArgumentNullException(nameof(taxStrategy));
    }
    // this function is to print a detailed receipt for the shopping cart. It calculates the subtotal of the items, applies the discount strategy to determine the discount amount, calculates the tax based on the discounted total and the tax strategy, and then computes the final total. The receipt includes a list of items with their prices and categories, as well as a breakdown of the subtotal, discount, after-discount amount, tax, and final total.
    public void PrintReceipt()
    {
        decimal subtotal = _items.Sum(p => p.Price); // calculate the subtotal by summing the prices of all items in the cart
        decimal discount = _discountStrategy.CalculateDiscount(subtotal);
        decimal afterDiscount = subtotal - discount;
        decimal tax = _taxStrategy.CalculateTax(afterDiscount, _items);
        decimal total = afterDiscount + tax;

        Console.WriteLine("==========================================");
        Console.WriteLine("               RECEIPT");
        Console.WriteLine("==========================================");

        foreach (var item in _items)
        {
            Console.WriteLine($"  - {item.Name} [{item.Category}]: {item.Price:0.00}");
        }

        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"  Subtotal        : {subtotal:0.00}");
        Console.WriteLine($"  Discount ({_discountStrategy.Name}): -{discount:0.00}");
        Console.WriteLine($"  After Discount  : {afterDiscount:0.00}");
        Console.WriteLine($"  Tax ({_taxStrategy.Name})      : +{tax:0.00}");
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"  TOTAL           : {total:0.00}");
        Console.WriteLine("==========================================\n");
    }
}