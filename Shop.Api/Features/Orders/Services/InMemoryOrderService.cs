using Shop.Api.Data;
using Shop.Api.Features.Orders.Models;

namespace Shop.Api.Features.Orders.Services;

public class InMemoryOrderService : IOrderServices
{
    private readonly List<Order> _orders = InMemoryDataSeeder.GetOrders();
    
    public IReadOnlyCollection<Order> GetAll() => _orders;
}