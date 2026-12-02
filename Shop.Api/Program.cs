using Scalar.AspNetCore;
using Shop.Api.Exceptions;
using Shop.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFrontendCors(builder.Configuration);

builder.Services.AddApiDocumentation();

// Add services to the container.
builder.Services.AddInfrastructureServices().AddApplicationServices();

builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.MapScalarApiReference();
}

app.UseExceptionHandler();

app.UseCors("Frontend");

app.MapControllers();

app.Run();
