using Shop.Api.Features.Products.Models;
using Shop.Api.Features.Products.Services;

namespace Shop.Api.Features.Products.Endpoints;

public static class ProductsEndPoints
{
    public static void MapProductsEndPoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products", GetAll);
        app.MapGet("/products/{id:int}", GetProductById);
        app.MapPost("/products", Create);
        app.MapPut("/products/{id:int}", Update);
        app.MapDelete("/products/{id:int}", Delete);
    }

    private static IResult GetAll(IProductService productServices)
    {
        var products = productServices.GetAllProducts();
        var response = products.Select(product =>
            new ProductsResponse(product.Id, product.Name, product.Price, product.InStock)
        );
        return Results.Ok(response);
    }
    
    private static IResult GetProductById(int id, IProductService productServices)
    {
        var product = productServices.GetByIdProduct(id);
        if (product is null)
            return Results.NotFound();
        
        var response = new ProductsResponse(product.Id, product.Name, product.Price, product.InStock);
        return Results.Ok(response);
    }

    private static IResult Create(CreateProductRequest request,IProductService productServices)
    {
        if(string.IsNullOrWhiteSpace(request.Name))
            return Results.BadRequest("Name is required");
        
        if(request.Price <= 0)
            return Results.BadRequest("Price must be greater than 0");
        
        var product = productServices.CreateProduct(request.Name, request.Price, request.InStock);
        var response = new ProductsResponse(product.Id, product.Name, product.Price, product.InStock);
        return Results.Created($"/products/{product.Id}", response);
    }
    
    private static IResult Update(int id, UpdateProductRequest request,IProductService productServices)
    {
        if(string.IsNullOrWhiteSpace(request.Name))
            return Results.BadRequest("Name is required");
        
        if(request.Price <= 0)
            return Results.BadRequest("Price must be greater than 0");
        
        var update = productServices.UpdateProduct(id,request.Name, request.Price, request.InStock);
        return !update ? Results.NotFound() : GetProductById(id, productServices);
    }

    private static IResult Delete(int id, IProductService productServices)
    {
        var deleted = productServices.DeleteProduct(id);
        return !deleted ? Results.NotFound() : Results.NoContent();
    }
}   

internal abstract record CreateProductRequest(string Name, decimal Price, bool InStock);
internal abstract record UpdateProductRequest(string Name, decimal Price, bool InStock);
