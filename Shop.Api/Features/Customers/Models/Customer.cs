namespace Shop.Api.Features.Customers.Models;

public class Customer(int id, string? name, string? email)
{
    public int Id { get; set; } = id;
    public string? Name { get; set; } = name;
    public string? Email { get; set; } = email;
}