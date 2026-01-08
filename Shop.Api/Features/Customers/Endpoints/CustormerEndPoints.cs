using Shop.Api.Features.Customers.Models;
using Shop.Api.Features.Customers.Services;

namespace Shop.Api.Features.Customers.Endpoints;

public static class CustormerEndPoints
{
    public static void MapCustomerEndPoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/customers", GetAllCustomers);
        app.MapGet("/customers/{id:int}", GetCustomer);
    }

    private static IResult GetAllCustomers(ICustomerService customerService)
    {
        var customers = customerService.GetAll();
        var response = customers.Select(customer => new CustomerResponse(customer.Id, customer.Name, customer.Email));
        return Results.Ok(response);
    }
    
    private static IResult GetCustomer(int id, ICustomerService customerService)
    {
        var customer = customerService.GetById(id);
        if (customer is null)
            return Results.NotFound();
        
        var response = new CustomerResponse(customer.Id, customer.Name, customer.Email) ;
        return Results.Ok(response);
    }
}