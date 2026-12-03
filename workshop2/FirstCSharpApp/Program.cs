using System;
using System.Globalization;
namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;
            // TODO 1-3: Input
            Console.WriteLine("Enter product name:");
            string? productName = Console.ReadLine();
            Console.WriteLine("Enter product price:");
            string? priceText = Console.ReadLine();
            Console.WriteLine("Enter product Quantity:");
            string? QuantityText = Console.ReadLine();
            // TODO 4: Validation

            bool validPrice = decimal.TryParse(priceText, out decimal unitPrice);
            bool validQuantity = int.TryParse(QuantityText, out int quantity);
            if (string.IsNullOrWhiteSpace(productName) 
            || !validPrice || !validQuantity 
            || unitPrice < 0 || quantity <=  0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 5a: Total and discount

            decimal total = unitPrice * quantity;
            decimal discount =  0m;
            if (total >= MinimumDiscount)
            {
                discount = total * DiscountRate;
            }
            
            

            // TODO 5b: VAT and net amount
            decimal subtotal = total - discount;
            decimal vat = subtotal * VatRate;
            decimal netAmount = subtotal + vat;
            // TODO 6: Output
            Console.WriteLine();
            Console.WriteLine("=== Product Summary ===");
            Console.WriteLine($"Product: {productName}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total: {total:N2}");
            Console.WriteLine($"Discount: {discount:N2}");
            Console.WriteLine($"VAT: {vat:N2}");
            Console.WriteLine($"Net Amount: {netAmount:N2}");
        }
    }
}