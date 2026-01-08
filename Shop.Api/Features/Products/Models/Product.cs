using System;

namespace Shop.Api.Features.Products.Models;

public class Product(int id, string name, decimal price, bool inStock)
{
    public int Id { get; set; } = id;
    public string? Name { get; set; } = name;
    public decimal Price { get; set; } = price;
    public bool InStock { get; set; } = inStock;
}
