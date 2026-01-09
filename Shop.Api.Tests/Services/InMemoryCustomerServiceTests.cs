namespace Shop.Api.Tests.Services;

public class InMemoryCustomerServiceTests
{
    private readonly InMemoryCustomerService _sut = new();

    [Fact]
    public void GetAll_ReturnsAllCustomers()
    {
        var customers = _sut.GetAll();
        
        customers.Should().NotBeEmpty();
        customers.Should().HaveCount(3);
    }

    [Fact]
    public void GetById_ReturnsCustomer_WhenExists()
    {
      var customerId = _sut.GetAll().First().Id;
      var customer = _sut.GetById(customerId);
      
      customer.Should().NotBeNull();
      customer.Id.Should().Be(customerId);
      customer.Email.Should().NotBeNullOrEmpty();

    }

    [Fact]
    public void GetById_ReturnsNull_WhenCustomerNotFound()
    {
        var customer = _sut.GetById(999);
        
        customer.Should().BeNull();
    }

    [Fact(DisplayName = "GetAll debe retornar datos precargados de InMemoryDataSeeder")]
    public void GetAll_ReturnsPreloadedData()
    {
        var customers = _sut.GetAll().ToList();
        
        customers.Should().HaveCount(3);
        customers.Should().AllSatisfy(c =>
        {
            c.Id.Should().BeGreaterThan(0);
            c.Name.Should().NotBeNullOrWhiteSpace();
            c.Email.Should().NotBeNullOrWhiteSpace();
        });
    }

    [Fact(DisplayName = "GetById debe retornar el cliente correcto")]
    public void GetById_ReturnsCorrectCustomer()
    {
        var allCustomers = _sut.GetAll().ToList();
        var firstCustomer = allCustomers.First();
        
        var customer = _sut.GetById(firstCustomer.Id);
        
        customer.Should().NotBeNull();
        customer!.Id.Should().Be(firstCustomer.Id);
        customer.Name.Should().Be(firstCustomer.Name);
        customer.Email.Should().Be(firstCustomer.Email);
    }

    [Fact(DisplayName = "GetById debe retornar null para ID negativo")]
    public void GetById_ReturnsNull_ForNegativeId()
    {
        var customer = _sut.GetById(-1);
        
        customer.Should().BeNull();
    }

    [Fact(DisplayName = "GetById debe retornar null para ID cero")]
    public void GetById_ReturnsNull_ForZeroId()
    {
        var customer = _sut.GetById(0);
        
        customer.Should().BeNull();
    }

    [Fact(DisplayName = "GetAll debe retornar clientes con emails válidos")]
    public void GetAll_ReturnsCustomersWithValidEmails()
    {
        var customers = _sut.GetAll();
        
        customers.Should().AllSatisfy(c =>
        {
            c.Email.Should().Contain("@");
            c.Email.Should().MatchRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        });
    }
}