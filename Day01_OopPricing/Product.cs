using System;
using System.Collections.Generic;
using System.Text;

// موذج المنتج (Product): يحتوي على Name، Price، و Category (مثل: "Electronics", "Food", "Books")


namespace Day01_OopPricing
{
    public class Product { 
    public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public Product(string name, decimal price, string category) {
            if (price < 0) { 
            throw new Exception("Price cannot be negative");
            }
            Name = name;
            Price = price;
            Category = category;
        }

    }
}
