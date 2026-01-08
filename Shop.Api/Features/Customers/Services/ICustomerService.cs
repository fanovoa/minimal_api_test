using Shop.Api.Features.Customers.Models;

namespace Shop.Api.Features.Customers.Services;

public interface ICustomerService
{
    IReadOnlyCollection<Customer> GetAll();
    Customer? GetById(int id);
    
}