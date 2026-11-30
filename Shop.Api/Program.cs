using Scalar.AspNetCore;
using Shop.Api.Data;
using Shop.Api.Exceptions;
using Shop.Api.Repositories;
using Shop.Api.Repositories.Interfaces;
using Shop.Api.Services;
using Shop.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
  options.AddPolicy(
    "Frontend",
    policy =>
    {
      policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod();
    }
  );
});

builder.Services.AddOpenApi(options =>
{
  options.AddDocumentTransformer(
    (document, context, cancellationToken) =>
    {
      document.Info = new()
      {
        Title = "Shop.Api",
        Version = "v1",
        Description = """
          A RESTful Shop app API built with ASP.NET Core and .NET 11.

          Provides endpoints for managing product categories,
          products, and inventory.
          """,
      };

      return Task.CompletedTask;
    }
  );
});

// Add services to the container.
builder.Services.AddSingleton<SqlConnectionFactory>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.MapScalarApiReference();
}

//Configure Middlewares
app.UseExceptionHandler();

app.UseCors("Frontend");
app.MapControllers();

app.Run();
