namespace Shop.Api.Tests.Services;

public class InMemoryProductServiceTests
{
    private readonly InMemoryProductService _sut = new();

    [Fact]
    public void Create_ShouldAddProductWithIncrementalId()
    {
        var created = _sut.CreateProduct("Celular", 55m, true);
        created.Id.Should().BeGreaterThan(0);
        _sut.GetAllProducts().Should().ContainEquivalentOf(created);
    }

    [Fact]
    public void Update_ShouldPersistChanges_WhenProductExists()
    {
        var existingId = _sut.GetAllProducts().First().Id;
        var updated = _sut.UpdateProduct(existingId, "Celular iphone", 140m, true);
        updated.Should().BeTrue();
        var product = _sut.GetByIdProduct(existingId);
        product?.Name.Should().Be("Celular iphone");
        product?.Price.Should().Be(140m);
        product?.InStock.Should().BeTrue();
        _sut.GetAllProducts().Should().ContainEquivalentOf(product);
    }

    [Fact]
    public void Update_ShouldReturnFalse_WhenProductNotFound()
    {
        var updated = _sut.UpdateProduct(999, "No encontrado", 140m, false);
        updated.Should().BeFalse();
    }

    [Fact]
    public void Delete_ShouldReturnFalse_WhenProductNotFound()
    {
        var deleted = _sut.DeleteProduct(999);
        deleted.Should().BeFalse();
    }
}