using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Helper class for Console UI interactions.
/// </summary>
public static class ConsoleUIHelper
{
    public static string ReadString(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var input = Console.ReadLine()?.Trim();
            if (required && string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Error: This field is required.");
                continue;
            }
            return input ?? string.Empty;
        }
    }

    public static int ReadInt(string prompt, int min = int.MinValue)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out int result) && result >= min)
            {
                return result;
            }
            Console.WriteLine($"Error: Please enter a valid integer (minimum: {min}).");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min = 0)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= min)
            {
                return result;
            }
            Console.WriteLine($"Error: Please enter a valid decimal number (minimum: {min}).");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime result))
            {
                return result;
            }
            Console.WriteLine("Error: Please enter a valid date (yyyy-MM-dd).");
        }
    }

    public static Product CaptureProduct()
    {
        Console.WriteLine("\n--- Register New Product ---");
        var sku = ReadString("SKU");
        var name = ReadString("Name");
        var brand = ReadString("Brand", required: false);
        var price = ReadDecimal("Price");
        var stock = ReadInt("Stock", min: 0);

        return new Product(0, sku)
        {
            Name = name,
            Brand = string.IsNullOrWhiteSpace(brand) ? null : brand,
            Price = price,
            Stock = stock
        };
    }

    public static Customer CaptureCustomer()
    {
        Console.WriteLine("\n--- Register New Customer ---");
        var name = ReadString("Full Name");
        var email = ReadString("Email");
        
        return new Customer 
        { 
            FullName = name, 
            Email = email 
        };
    }

    public static async Task<Sale?> CaptureSale(IGetAllProductsUseCase getAllProductsUseCase)
    {
        Console.WriteLine("\n--- Register New Sale ---");
        
        // 1. Show available products
        Console.WriteLine("Available Products:");
        var products = new List<Product>();
        await foreach (var p in getAllProductsUseCase.ExecuteAsync())
        {
            if (p.Stock > 0)
            {
                products.Add(p);
                Console.WriteLine($"{p.ProductID}. {p.Name} (Stock: {p.Stock}, Price: {p.Price:C})");
            }
        }

        if (!products.Any())
        {
            Console.WriteLine("No products with stock available.");
            return null;
        }

        var folio = $"FOL-{DateTime.Now:yyyyMMddHHmmss}";
        var sale = new Sale(0, folio);

        bool adding = true;
        while (adding)
        {
            int productId = ReadInt("Enter Product ID to add to sale (0 to finish)");
            if (productId == 0) break;

            var product = products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
            {
                Console.WriteLine("Product not found or has no stock.");
                continue;
            }

            int qty = ReadInt($"Enter quantity for {product.Name} (Max {product.Stock})", min: 1);
            if (qty > product.Stock)
            {
                Console.WriteLine("Insufficient stock.");
                continue;
            }

            sale.AddDetail(product, qty);
            Console.WriteLine($"Added {qty} x {product.Name} to sale.");

            if (ReadString("Add another product? (y/n)").ToLower() != "y")
            {
                adding = false;
            }
        }

        if (!sale.Details.Any())
        {
            Console.WriteLine("Sale cancelled: no products added.");
            return null;
        }

        return sale;
    }
}
