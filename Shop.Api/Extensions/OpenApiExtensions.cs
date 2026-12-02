namespace Shop.Api.Extensions;

public static class OpenApiExtensions
{
  public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
  {
    services.AddOpenApi(options =>
    {
      options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
          document.Info = new()
          {
            Title = "Shop.Api",
            Version = "v1",
            Description = """
              A RESTful Shop app API built with ASP.NET Core.

              Provides endpoints for managing product
              categories, products, and inventory.
              """,
          };

          return Task.CompletedTask;
        }
      );
    });

    return services;
  }
}
