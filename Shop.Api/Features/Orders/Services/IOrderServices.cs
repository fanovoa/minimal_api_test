using Shop.Api.Features.Orders.Models;

namespace Shop.Api.Features.Orders.Services;

public interface IOrderServices
{
    IReadOnlyCollection<Order> GetAll();
    
}