namespace Shop.Api.Features.Products.Models;

public record ProductsResponse(int Id , string? Name, decimal Price, bool InStock);