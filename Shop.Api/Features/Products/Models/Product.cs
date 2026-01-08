using System;

namespace Shop.Api.Features.Products.Models;

public class Product(int id, string name, decimal price, bool inStock)
{
    public int Id { get; } = id;
    public string? Name { get; } = name;
    public decimal Price { get; } = price;
    public bool InStock { get; } = inStock;
}
