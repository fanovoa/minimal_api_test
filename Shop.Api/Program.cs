using Scalar.AspNetCore;
using Shop.Api.Features.Customers.Endpoints;
using Shop.Api.Features.Customers.Services;
using Shop.Api.Features.Products.Endpoints;
using Shop.Api.Features.Products.Services;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI nativo
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductService, InMemoryProductService>();
builder.Services.AddSingleton<ICustomerService, InMemoryCustomerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // JSON
    app.MapScalarApiReference();    // UI moderna
}

app.UseHttpsRedirection();

app.MapGet("/", () => "Shop API is running!");
app.MapProductsEndPoint();
app.MapCustomerEndPoint();

app.Run();

public partial class Program { }