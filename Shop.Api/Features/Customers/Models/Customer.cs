namespace Shop.Api.Features.Customers.Models;

public class Customer(int id, string? name, string? email)
{
    public int Id { get; } = id;
    public string? Name { get; } = name;
    public string? Email { get; } = email;
}