using Day01_OopPricing;
using Day01_OopPricing.Cart;
using Day01_OopPricing.Discounts;
using Day01_OopPricing.Taxes;

var cart = new ShoppingCart(
    new PercentageDiscountStrategy(0.15m),
    new CategoryTaxStrategy()
);

cart.AddProduct(new Product("Clean Code", 40m, "Books"));
cart.AddProduct(new Product("Wireless Mouse", 60m, "Electronics"));
cart.AddProduct(new Product("Coffee Beans", 20m, "Food"));

// 1. here, we set a percentage discount of 15% and a category-based tax strategy for the shopping cart, and then print the receipt to show the totals after applying these strategies.
cart.PrintReceipt();

// 2. we set a fixed amount discount of 25 and a standard tax rate of 10% for the shopping cart, and then print the receipt to show the updated totals after applying these strategies.
cart.SetDiscountStrategy(new FixedAmountDiscountStrategy(25m));
cart.SetTaxStrategy(new StandardTaxStrategy(0.10m));
cart.PrintReceipt();

// 3. we set no discount and a standard tax rate of 10% for the shopping cart, and then print the receipt to show the totals after applying these strategies.
cart.SetDiscountStrategy(new NoDiscountStrategy());
cart.SetTaxStrategy(new StandardTaxStrategy(0.10m));
cart.PrintReceipt();