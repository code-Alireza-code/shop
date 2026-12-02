using Shop.Api.Repositories;
using Shop.Api.Repositories.Interfaces;
using Shop.Api.Services;
using Shop.Api.Services.Interfaces;

namespace Shop.Api.Extensions;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    services.AddScoped<ICategoryRepository, CategoryRepository>();
    services.AddScoped<ICategoryService, CategoryService>();
    services.AddScoped<IProductRepository, ProductRepository>();
    services.AddScoped<IProductService, ProductService>();
    services.AddScoped<IInventoryRepository, InventoryRepository>();
    services.AddScoped<IInventoryService, InventoryService>();

    return services;
  }
}
