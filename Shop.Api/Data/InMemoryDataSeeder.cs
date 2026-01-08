using System;
using Shop.Api.Features.Products.Models;

namespace Shop.Api.Data;

public static class InMemoryDataSeeder
{
    public static List<Product> GetProducts() =>
    [
        new (1, "Mouse", 15m, true),
        new (2, "Teclado", 30m, true),
        new (3, "Monitor", 120m, false)
    ];
}
