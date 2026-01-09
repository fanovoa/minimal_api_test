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
        
        var notFound = result.Should().BeOfType<NotFound>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        
    }

    [Fact]
    public void CreateProduct_ReturnsCreatedWithPayload()
    {
        var request = new CreateProductRequest("Laptop",1500m,true);
        var createProduct = new Product(10, request.Name, request.Price, request.InStock);
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.CreateProduct(request.Name, request.Price, request.InStock)).Returns(createProduct);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
        var created = result.Should().BeOfType<Created<ProductsResponse>>().Subject;
        
        created.StatusCode.Should().Be(StatusCodes.Status201Created);
        created.Value.Should().BeOfType<ProductsResponse>();
        created.Value.Should().BeEquivalentTo(new ProductsResponse(createProduct.Id, createProduct.Name,
            createProduct.Price, createProduct.InStock));

    }

    [Fact]
    public void CreateProduct_ReturnsBadRequest_WhenPriceIsNegative()
    {
        var request = new CreateProductRequest("Laptop",-1m,true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
      
        result.Should().BeOfType<BadRequest<string>>().Which.Value.Should().Be("Price must be greater than 0");
        
    }

    [Fact]
    public void UpdateProduct_ReturnsOk_WhenUpdateSucceeds()
    {
        const int productId = 1;
        const string name = "Actualiza producto";
        const decimal price = 100m;
        const bool inStock = false;
        var updatedProduct = new Product(productId, name, price, inStock);
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.UpdateProduct(productId,name, price, inStock)).Returns(true);
        serviceMock.Setup(s => s.GetByIdProduct(productId)).Returns(updatedProduct);
        
        var request = new UpdateProductRequest(name, price, inStock);
        var result = ProductsEndPoints.Update(productId, request, serviceMock.Object);
        
        var okResult = result.Should().BeOfType<Ok<ProductsResponse>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(new ProductsResponse(updatedProduct.Id, updatedProduct.Name,updatedProduct.Price, updatedProduct.InStock));
    }

    [Fact]
    public void UpdateProduct_ReturnsNotFound_WhenServiceReturnsFalse()
    {
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.UpdateProduct(It.IsAny<int>(),It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<bool>())).Returns(false);
        
        var request = new UpdateProductRequest("Producto actualizado", 100m, true);
        var result = ProductsEndPoints.Update(99, request, serviceMock.Object);
        
        var notFound = result.Should().BeOfType<NotFound>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        
    }

    [Fact]
    public void DeleteProduct_ReturnsNoContent_WhenDeletionSucceeds()
    {
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.DeleteProduct(1)).Returns(true);
        
        var result = ProductsEndPoints.Delete(1, serviceMock.Object);
        
        var noContent = result.Should().BeOfType<NoContent>().Subject;
        noContent.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        
    }

    [Fact]
    public void DeleteProduct_ReturnsNotFound_WhenDeletionFails()
    {
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(s => s.DeleteProduct(It.IsAny<int>())).Returns(false);
        
        var result = ProductsEndPoints.Delete(900, serviceMock.Object); 
        
        var notFound = result.Should().BeOfType<NotFound>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }

    [Fact(DisplayName = "CreateProduct debe retornar BadRequest cuando el nombre está vacío")]
    public void CreateProduct_ReturnsBadRequest_WhenNameIsEmpty()
    {
        var request = new CreateProductRequest("", 100m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Name is required");
    }

    [Fact(DisplayName = "CreateProduct debe retornar BadRequest cuando el nombre es null")]
    public void CreateProduct_ReturnsBadRequest_WhenNameIsNull()
    {
        var request = new CreateProductRequest(null!, 100m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Name is required");
    }

    [Fact(DisplayName = "CreateProduct debe retornar BadRequest cuando el nombre es solo espacios")]
    public void CreateProduct_ReturnsBadRequest_WhenNameIsWhitespace()
    {
        var request = new CreateProductRequest("   ", 100m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Name is required");
    }

    [Fact(DisplayName = "CreateProduct debe retornar BadRequest cuando el precio es cero")]
    public void CreateProduct_ReturnsBadRequest_WhenPriceIsZero()
    {
        var request = new CreateProductRequest("Producto", 0m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Create(request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Price must be greater than 0");
    }

    [Fact(DisplayName = "UpdateProduct debe retornar BadRequest cuando el nombre está vacío")]
    public void UpdateProduct_ReturnsBadRequest_WhenNameIsEmpty()
    {
        var request = new UpdateProductRequest("", 100m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Update(1, request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Name is required");
    }

    [Fact(DisplayName = "UpdateProduct debe retornar BadRequest cuando el precio es negativo")]
    public void UpdateProduct_ReturnsBadRequest_WhenPriceIsNegative()
    {
        var request = new UpdateProductRequest("Producto", -50m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Update(1, request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Price must be greater than 0");
    }

    [Fact(DisplayName = "UpdateProduct debe retornar BadRequest cuando el precio es cero")]
    public void UpdateProduct_ReturnsBadRequest_WhenPriceIsZero()
    {
        var request = new UpdateProductRequest("Producto", 0m, true);
        var serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        
        var result = ProductsEndPoints.Update(1, request, serviceMock.Object);
        
        result.Should().BeOfType<BadRequest<string>>()
            .Which.Value.Should().Be("Price must be greater than 0");
    }
}