using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Tests.EndPoints;

public class ProductsEndpointsTests
{
    [Fact]
    public void GetAllProducts_ReturnsOkWithProducts()
    {
        var products = new[]
        {
            new Product(1,"Mouse",15m,true),
            new Product(2,"Teclado",30m,true),
            new Product(3,"Monitor",150m,false),
        };

        var servicesMock = new Mock<IProductService>();
        servicesMock.Setup(s => s.GetAllProducts()).Returns(products);

        var result = ProductsEndPoints.GetAll(servicesMock.Object);
        var okResult = result.Should().BeOfType<Ok<IEnumerable<ProductsResponse>>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().HaveCount(3);
        okResult.Value.Should().AllSatisfy(product =>
        {
            product.Id.Should().BeGreaterThan(0);
            product.Name.Should().NotBeNullOrEmpty();
            product.Price.Should().BeGreaterThan(0);
        });
    }

    [Fact]
    public void GetProductById_ReturnsOKWhithProduct()
    {
        var product = new Product(1,"Laptop",1500m,true);
        var servicesMock = new Mock<IProductService>();
        servicesMock.Setup(s => s.GetByIdProduct(1)).Returns(product);
        
        var result = ProductsEndPoints.GetProductById(1, servicesMock.Object);
        
        var foundProduct = result.Should().BeOfType<Ok<ProductsResponse>>().Subject;
        foundProduct.StatusCode.Should().Be(StatusCodes.Status200OK);
        foundProduct.Value.Should().NotBeNull();
        
    }

    [Fact]
    public void GetProductById_ReturnsNotFound_WhenProductDoesNotExist()
    {
   
        var servicesMock = new Mock<IProductService>();
        servicesMock.Setup(s => s.GetByIdProduct(It.IsAny<int>())).Returns((Product?)null);
        
        var result = ProductsEndPoints.GetProductById(56, servicesMock.Object);
        
        var foundProduct = result.Should().BeOfType<NotFound>().Subject;
        foundProduct.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        
    }
    [Fact(Skip = "Pendiente de implementación")]
    public void CreateProduct_ReturnsCreatedWithPayload()
    {}
    [Fact(Skip = "Pendiente de implementación")]
    public void CreateProduct_ReturnsBadRequest_WhenPriceIsNegative()
    {}
    [Fact(Skip = "Pendiente de implementación")]
    public void UpdateProduct_ReturnsOk_WhenUpdateSucceeds()
    {}
    [Fact(Skip = "Pendiente de implementación")]
    public void UpdateProduct_ReturnsNotFound_WhenServiceReturnsFalse()
    {}
    [Fact(Skip = "Pendiente de implementación")]
    public void DeleteProduct_ReturnsNoContent_WhenDeletionSucceeds()
    {}
    [Fact(Skip = "Pendiente de implementación")]
    public void DeleteProduct_ReturnsNotFound_WhenDeletionFails()
    {}
}