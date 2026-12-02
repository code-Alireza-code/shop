using Shop.Api.Data;

namespace Shop.Api.Extensions;

public static class InfrastructureServicesExtensions
{
  public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
  {
    services.AddSingleton<SqlConnectionFactory>();

    return services;
  }
}
