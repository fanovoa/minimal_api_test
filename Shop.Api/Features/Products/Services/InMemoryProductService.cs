using Shop.Api.Data;
using Shop.Api.Features.Products.Models;

namespace Shop.Api.Features.Products.Services;

public class InMemoryProductService :IProductService
{
    private readonly List<Product> _products = InMemoryDataSeeder.GetProducts();

    public IReadOnlyCollection<Product> GetAllProducts() => _products;

    public Product? GetByIdProduct(int id) => _products.FirstOrDefault(product => product.Id == id);

    public Product CreateProduct(string name, decimal price, bool inStock)
    {
        var nextId = _products.Max(p => p.Id) + 1;
        var product = new Product(nextId, name, price, inStock);
        _products.Add(product);
        return product;
    }

    public bool DeleteProduct(int id)
    {
        var product = GetByIdProduct(id);
        if( product is null ) return false;
        _products.Remove(product);
        return true;
    }

    public bool UpdateProduct(int id, string name, decimal price, bool inStock)
    {
        var product = GetByIdProduct(id);
        if (product is null) return false;
        var index = _products.IndexOf(product);
        _products[index] = new Product(id, name, price, inStock);
        return true;
    }
}