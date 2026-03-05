using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using UTMMartek_Lalo.Infrastructure;
using UTMMartek_Lalo.Core.UseCases;
using UTMMartek_Lalo.Application;
using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;

// 1. Host Application Builder
var builder = Host.CreateApplicationBuilder(args);

// 2. Environment & Configuration
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// 3. Service Registration
builder.Services.AddInfrastructure();

// Register Use Cases (Application Layer)
builder.Services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
builder.Services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
builder.Services.AddScoped<IFindProductsByFilterUseCase, FindProductsByFilterUseCaseImpl>();
builder.Services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
builder.Services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
builder.Services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
builder.Services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

builder.Services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
builder.Services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
builder.Services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
builder.Services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
builder.Services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

// Register Customer Use Cases
builder.Services.AddScoped<IGetAllCustomersUseCase, GetAllCustomersUseCaseImpl>();
builder.Services.AddScoped<IGetCustomerByIdUseCase, GetCustomerByIdUseCaseImpl>();
builder.Services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCaseImpl>();

// 4. Build Host
using IHost host = builder.Build();

// 5. Interactive CLI Menu
await RunMenuAsync(host.Services);

static async Task RunMenuAsync(IServiceProvider services)
{
    bool exit = false;
    
    // ASCII Art using Raw String Literal
    const string logo = """
        ========================================
           UTM Martek - Lalo Management System
        ========================================
        """;

    while (!exit)
    {
        Console.Clear();
        Console.WriteLine(logo);
        Console.WriteLine("1. List All Products");
        Console.WriteLine("2. Find Product by ID");
        Console.WriteLine("3. Register New Product");
        Console.WriteLine("4. Check Low Stock Alerts");
        Console.WriteLine("5. Consult Sales by Date");
        Console.WriteLine("6. List All Customers");
        Console.WriteLine("7. Find Customer by ID");
        Console.WriteLine("8. Register New Customer");
        Console.WriteLine("9. Register New Sale");
        Console.WriteLine("10. Consult Sale History");
        Console.WriteLine("11. Exit");
        Console.Write("\nSelect an option: ");

        var choice = Console.ReadLine();

        // Create a scope for each operation to resolve scoped services
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        try
        {
            switch (choice)
            {
                case "1":
                    await ListAllProductsAsync(sp.GetRequiredService<IGetAllProductsUseCase>());
                    break;
                case "2":
                    await FindProductByIdAsync(sp.GetRequiredService<IGetProductByIdUseCase>());
                    break;
                case "3":
                    await RegisterProductAsync(sp.GetRequiredService<ICreateProductUseCase>());
                    break;
                case "4":
                    await CheckLowStockAsync(sp.GetRequiredService<ILowStockAlertUseCase>());
                    break;
                case "5":
                    await ConsultSalesByDateAsync(sp.GetRequiredService<IFetchSalesByFilterUseCase>());
                    break;
                case "6":
                    await ListAllCustomersAsync(sp.GetRequiredService<IGetAllCustomersUseCase>());
                    break;
                case "7":
                    await FindCustomerByIdAsync(sp.GetRequiredService<IGetCustomerByIdUseCase>());
                    break;
                case "8":
                    await RegisterCustomerAsync(sp.GetRequiredService<ICreateCustomerUseCase>());
                    break;
                case "9":
                    await RegisterSaleAsync(
                        sp.GetRequiredService<ICreateSaleUseCase>(), 
                        sp.GetRequiredService<IGetAllProductsUseCase>());
                    break;
                case "10":
                    await ListSaleHistoryAsync(sp.GetRequiredService<IFetchAllSalesUseCase>());
                    break;
                case "11":
                    exit = true;
                    Console.WriteLine("Exiting... Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Press any key to try again.");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR]: {ex.Message}");
            Console.WriteLine("Press any key to return to menu.");
            Console.ReadKey();
        }
    }
}

static async Task ListAllProductsAsync(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- Product List ---");
    int count = 0;
    await foreach (var product in useCase.ExecuteAsync())
    {
        Console.WriteLine($"ID: {product.ProductID} | SKU: {product.SKU} | Name: {product.Name} | Price: {product.Price:C} | Stock: {product.Stock}");
        count++;
    }
    
    if (count == 0) Console.WriteLine("No products found.");
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task FindProductByIdAsync(IGetProductByIdUseCase useCase)
{
    Console.WriteLine("\n--- Find Product ---");
    int id = ConsoleUIHelper.ReadInt("Enter Product ID");

    var product = await useCase.ExecuteAsync(id);
    if (product != null)
    {
        Console.WriteLine($"\nFound: {product.Name}");
        Console.WriteLine($"SKU: {product.SKU}");
        Console.WriteLine($"Brand: {product.Brand ?? "N/A"}");
        Console.WriteLine($"Price: {product.Price:C}");
        Console.WriteLine($"Stock: {product.Stock}");
    }
    else
    {
        Console.WriteLine("Product not found.");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task RegisterProductAsync(ICreateProductUseCase useCase)
{
    var product = ConsoleUIHelper.CaptureProduct();
    await useCase.ExecuteAsync(product);
    Console.WriteLine("\nProduct registered successfully!");
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
}

static async Task CheckLowStockAsync(ILowStockAlertUseCase useCase)
{
    Console.WriteLine("\n--- Low Stock Alerts ---");
    int threshold = ConsoleUIHelper.ReadInt("Enter Stock Threshold (e.g., 5)");

    Console.WriteLine($"\nProducts with Stock <= {threshold}:");
    int count = 0;
    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        Console.WriteLine($"[ALERT] SKU: {product.SKU} | Name: {product.Name} | Stock: {product.Stock}");
        count++;
    }

    if (count == 0) Console.WriteLine("All products have sufficient stock levels.");
    else Console.WriteLine($"\nTotal Alerts: {count}");

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task ConsultSalesByDateAsync(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- Consultar Ventas por Fecha ---");
    
    DateTime startDate = ConsoleUIHelper.ReadDateTime("Fecha de Inicio");
    DateTime endDate;
    
    while (true)
    {
        endDate = ConsoleUIHelper.ReadDateTime("Fecha de Fin");
        if (endDate >= startDate) break;
        Console.WriteLine("Error: La fecha de fin no puede ser anterior a la fecha de inicio.");
    }

    var filter = new SaleFilter(StartDate: startDate) { EndDate = endDate };

    Console.WriteLine($"\nBuscando ventas desde {startDate:yyyy-MM-dd} hasta {endDate:yyyy-MM-dd}...\n");
    
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine($"{"Folio",-15} | {"Fecha",-12} | {"Monto Total",15}");
    Console.WriteLine("------------------------------------------------------------");

    int count = 0;
    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        Console.WriteLine($"{sale.Folio,-15} | {sale.SaleDate,-12:yyyy-MM-dd} | {sale.TotalSale,15:C}");
        count++;
    }

    if (count == 0)
    {
        Console.WriteLine("No se encontraron ventas en el rango especificado.");
    }
    else
    {
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"Total de ventas encontradas: {count}");
    }

    Console.WriteLine("\nPresione cualquier tecla para continuar...");
    Console.ReadKey();
}

static async Task ListAllCustomersAsync(IGetAllCustomersUseCase useCase)
{
    Console.WriteLine("\n--- Customer List ---");
    var customers = await useCase.ExecuteAsync();
    int count = 0;
    foreach (var customer in customers)
    {
        Console.WriteLine($"ID: {customer.CustomerId} | Name: {customer.FullName} | Email: {customer.Email} | Active: {customer.IsActive}");
        count++;
    }
    
    if (count == 0) Console.WriteLine("No customers found.");
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task FindCustomerByIdAsync(IGetCustomerByIdUseCase useCase)
{
    Console.WriteLine("\n--- Find Customer ---");
    int id = ConsoleUIHelper.ReadInt("Enter Customer ID");

    var customer = await useCase.ExecuteAsync(id);
    if (customer != null)
    {
        Console.WriteLine($"\nFound: {customer.FullName}");
        Console.WriteLine($"Email: {customer.Email}");
        Console.WriteLine($"Active: {customer.IsActive}");
    }
    else
    {
        Console.WriteLine("Customer not found.");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task RegisterCustomerAsync(ICreateCustomerUseCase useCase)
{
    var customer = ConsoleUIHelper.CaptureCustomer();
    await useCase.ExecuteAsync(customer);
    Console.WriteLine("\nCustomer registered successfully!");
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
}

static async Task RegisterSaleAsync(ICreateSaleUseCase createSaleUseCase, IGetAllProductsUseCase getAllProductsUseCase)
{
    var sale = await ConsoleUIHelper.CaptureSale(getAllProductsUseCase);
    if (sale != null)
    {
        await createSaleUseCase.ExecuteAsync(sale);
        Console.WriteLine($"\nSale registered successfully! Folio: {sale.Folio}");
        Console.WriteLine($"Total items: {sale.TotalItems}");
        Console.WriteLine($"Total amount: {sale.TotalSale:C}");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

static async Task ListSaleHistoryAsync(IFetchAllSalesUseCase useCase)
{
    Console.WriteLine("\n--- Sale History ---");
    
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine($"{"Folio",-15} | {"Fecha",-12} | {"Artículos",10} | {"Total",12}");
    Console.WriteLine("------------------------------------------------------------");

    int count = 0;
    await foreach (var sale in useCase.ExecuteAsync())
    {
        Console.WriteLine($"{sale.Folio,-15} | {sale.SaleDate,-12:yyyy-MM-dd} | {sale.TotalItems,10} | {sale.TotalSale,12:C}");
        count++;
    }

    if (count == 0)
    {
        Console.WriteLine("No sales recorded yet.");
    }
    else
    {
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"Total sales found: {count}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
