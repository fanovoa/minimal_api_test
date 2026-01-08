using Shop.Api.Data;
using Shop.Api.Features.Customers.Models;

namespace Shop.Api.Features.Customers.Services;

public class InMemoryCustomerService:ICustomerService
{
    private readonly List<Customer> _customers = InMemoryDataSeeder.GetCustomers();

    public IReadOnlyCollection<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(customer => customer.Id == id);
}