using System;
using Shop.Api.Features.Customers.Models;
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
    
    
    public static List<Customer> GetCustomers() =>
    [
        new (1, "Fabian Novoa", "fab@correo.com"),
        new (2, "Manchas Novoa", "manchas@correo.com"),
        new (3, "Winter Novoa", "winter@correo.com"),
    ];
}
