using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Infrastructure.Persistence;
using UTMMartek_Lalo.Infrastructure.Repositories;

namespace UTMMartek_Lalo.Infrastructure;

/// <summary>
/// Infrastructure registration extension using C# 14 extension blocks.
/// </summary>
public static class DependencyInjectionExtensions
{
    extension (IServiceCollection services)
    {
        /// <summary>
        /// Registers persistence services and repositories.
        /// </summary>
        public IServiceCollection AddInfrastructure()
        {
            // Configuration & Validation
            services.AddOptions<DatabaseOptions>()
                .Configure<Microsoft.Extensions.Configuration.IConfiguration>((options, configuration) => 
                {
                    options.DefaultConnection = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
                })
                .Validate(options => 
                {
                    return !string.IsNullOrWhiteSpace(options.DefaultConnection);
                }, "The DefaultConnection field is required.")
                .ValidateOnStart();

            // Persistence Core
            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

            // Repositories (Native AOT compatible)
            services.AddScoped<IProductRepository, ProductRepositoryImpl>();
            services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();

            return services;
        }
    }
}
