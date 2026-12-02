namespace Shop.Api.Extensions;

public static class CorsExtensions
{
  public static IServiceCollection AddFrontendCors(
    this IServiceCollection services,
    IConfiguration configuration
  )
  {
    var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

    services.AddCors(options =>
    {
      options.AddPolicy(
        "Frontend",
        policy =>
        {
          policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
        }
      );
    });

    return services;
  }
}
