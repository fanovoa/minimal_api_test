using Shop.Api.Data;

namespace Shop.Api.Tests.Services;

public class InMemoryDataSeederTests
{
    [Fact(DisplayName = "GetProducts debe retornar colección no vacía")]
    public void GetProducts_ReturnsNonEmptyCollection()
    {
        var products = InMemoryDataSeeder.GetProducts();
        
        products.Should().NotBeNull();
        products.Should().NotBeEmpty();
        products.Should().HaveCountGreaterThan(0);
    }

    [Fact(DisplayName = "GetProducts debe retornar todos los productos con IDs válidos")]
    public void GetProducts_AllProductsHaveValidIds()
    {
        var products = InMemoryDataSeeder.GetProducts();
        
        products.Should().AllSatisfy(p =>
        {
            p.Id.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetProducts debe retornar todos los productos con precios positivos")]
    public void GetProducts_AllProductsHavePositivePrices()
    {
        var products = InMemoryDataSeeder.GetProducts();
        
        products.Should().AllSatisfy(p =>
        {
            p.Price.Should().BeGreaterThan(0m);
        });
    }

    [Fact(DisplayName = "GetProducts debe retornar productos con nombres válidos")]
    public void GetProducts_AllProductsHaveValidNames()
    {
        var products = InMemoryDataSeeder.GetProducts();
        
        products.Should().AllSatisfy(p =>
        {
            p.Name.Should().NotBeNullOrWhiteSpace();
        });
    }

    [Fact(DisplayName = "GetProducts debe retornar IDs únicos")]
    public void GetProducts_AllProductsHaveUniqueIds()
    {
        var products = InMemoryDataSeeder.GetProducts();
        var ids = products.Select(p => p.Id).ToList();
        
        ids.Should().OnlyHaveUniqueItems();
    }

    [Fact(DisplayName = "GetCustomers debe retornar colección no vacía")]
    public void GetCustomers_ReturnsNonEmptyCollection()
    {
        var customers = InMemoryDataSeeder.GetCustomers();
        
        customers.Should().NotBeNull();
        customers.Should().NotBeEmpty();
        customers.Should().HaveCountGreaterThan(0);
    }

    [Fact(DisplayName = "GetCustomers debe retornar todos los clientes con IDs válidos")]
    public void GetCustomers_AllCustomersHaveValidIds()
    {
        var customers = InMemoryDataSeeder.GetCustomers();
        
        customers.Should().AllSatisfy(c =>
        {
            c.Id.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetCustomers debe retornar todos los clientes con emails válidos")]
    public void GetCustomers_AllCustomersHaveValidEmails()
    {
        var customers = InMemoryDataSeeder.GetCustomers();
        
        customers.Should().AllSatisfy(c =>
        {
            c.Email.Should().NotBeNullOrWhiteSpace();
            c.Email.Should().Contain("@");
            c.Email.Should().MatchRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        });
    }

    [Fact(DisplayName = "GetCustomers debe retornar clientes con nombres válidos")]
    public void GetCustomers_AllCustomersHaveValidNames()
    {
        var customers = InMemoryDataSeeder.GetCustomers();
        
        customers.Should().AllSatisfy(c =>
        {
            c.Name.Should().NotBeNullOrWhiteSpace();
        });
    }

    [Fact(DisplayName = "GetCustomers debe retornar IDs únicos")]
    public void GetCustomers_AllCustomersHaveUniqueIds()
    {
        var customers = InMemoryDataSeeder.GetCustomers();
        var ids = customers.Select(c => c.Id).ToList();
        
        ids.Should().OnlyHaveUniqueItems();
    }

    [Fact(DisplayName = "GetOrders debe retornar colección no vacía")]
    public void GetOrders_ReturnsNonEmptyCollection()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        
        orders.Should().NotBeNull();
        orders.Should().NotBeEmpty();
        orders.Should().HaveCountGreaterThan(0);
    }

    [Fact(DisplayName = "GetOrders debe retornar todas las órdenes con IDs válidos")]
    public void GetOrders_AllOrdersHaveValidIds()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        
        orders.Should().AllSatisfy(o =>
        {
            o.Id.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetOrders debe retornar todas las órdenes con fechas válidas")]
    public void GetOrders_AllOrdersHaveValidDates()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        var now = DateTime.UtcNow;
        
        orders.Should().AllSatisfy(o =>
        {
            o.OrderDate.Should().BeBefore(now.AddMinutes(1));
            o.OrderDate.Should().BeAfter(now.AddDays(-1));
        });
    }

    [Fact(DisplayName = "GetOrders debe retornar todas las órdenes con cantidades positivas")]
    public void GetOrders_AllOrdersHavePositiveQuantities()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        
        orders.Should().AllSatisfy(o =>
        {
            o.Quantity.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetOrders debe retornar órdenes con referencias válidas a productos")]
    public void GetOrders_AllOrdersHaveValidProductReferences()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        
        orders.Should().AllSatisfy(o =>
        {
            o.ProductId.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetOrders debe retornar órdenes con referencias válidas a clientes")]
    public void GetOrders_AllOrdersHaveValidCustomerReferences()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        
        orders.Should().AllSatisfy(o =>
        {
            o.CustomerId.Should().BeGreaterThan(0);
        });
    }

    [Fact(DisplayName = "GetOrders debe retornar IDs únicos")]
    public void GetOrders_AllOrdersHaveUniqueIds()
    {
        var orders = InMemoryDataSeeder.GetOrders();
        var ids = orders.Select(o => o.Id).ToList();
        
        ids.Should().OnlyHaveUniqueItems();
    }
}
