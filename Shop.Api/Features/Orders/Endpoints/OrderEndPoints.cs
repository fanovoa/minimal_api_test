using Shop.Api.Features.Customers.Services;
using Shop.Api.Features.Orders.Models;
using Shop.Api.Features.Orders.Services;
using Shop.Api.Features.Products.Services;

namespace Shop.Api.Features.Orders.Endpoints;

public static class OrderEndPoints
{
    public static void MapOrderEndPoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/orders", GetAllOrders);
    }

    private static IResult GetAllOrders(IOrderServices orderServices, ICustomerService customerServices, IProductService productService)
    {
        var orders = orderServices.GetAll().ToList();
        var customers = customerServices.GetAll().ToList();
        var products = productService.GetAllProducts().ToList();
        
        var response = 
            from o in orders 
            join c in customers on o.CustomerId  equals c.Id
            join p in products on o.ProductId equals p.Id
            select new OrderResponse(o.Id, o.OrderDate, c.Name, c.Email, p.Name, p.Price, o.Quantity, o.Total);
        
        return Results.Ok(response);
        
    }
}