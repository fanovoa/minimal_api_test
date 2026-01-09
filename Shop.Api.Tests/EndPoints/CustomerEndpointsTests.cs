namespace Shop.Api.Tests.EndPoints;

public class CustomerEndpointsTests
{
    [Fact]
    public void GetAllCustomers_ReturnsOkWithCustomers()
    {
        var customers = new[]
        {
            new Customer(1, "Victor", "victor@correo.com"),
            new Customer(2, "Juan", "juan@correo.edu.co")
        };

        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetAll()).Returns(customers);
        var result = CustomerEndPoints.GetAllCustomers(servicesMock.Object);
        
        var okResult = result.Should().BeOfType<Ok<IEnumerable<CustomerResponse>>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().HaveCount(2);
        okResult.Value.Should().AllSatisfy(customer =>
        {
            customer.Id.Should().BeGreaterThan(0);
            customer.Name.Should().NotBeNullOrEmpty();
            customer.Email.Should().NotBeNullOrEmpty();
        });

    }

    [Fact]
    public void GetCustomerById_ReturnsOk_WhenExists()
    {
        var customer = new Customer(1, "Victor", "victor@correo.com");
        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetById(1)).Returns(customer);
        
        var result = CustomerEndPoints.GetCustomer(1, servicesMock.Object);
        
        var okResult = result.Should().BeOfType<Ok<CustomerResponse>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().NotBeNull();
        okResult.Value.Should().BeEquivalentTo(new CustomerResponse(customer.Id, customer.Name, customer.Email));
    }

    [Fact]
    public void GetCustomerById_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetById(It.IsAny<int>())).Returns((Customer?)null);
        
        var result = CustomerEndPoints.GetCustomer(999, servicesMock.Object);
        
        var okResult = result.Should().BeOfType<NotFound>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
       
    }

    [Fact(DisplayName = "GetAllCustomers debe retornar estructura JSON correcta")]
    public void GetAllCustomers_ReturnsCorrectJsonStructure()
    {
        var customers = new[]
        {
            new Customer(1, "Pedro", "pedro@test.com"),
            new Customer(2, "Maria", "maria@test.com")
        };

        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetAll()).Returns(customers);
        
        var result = CustomerEndPoints.GetAllCustomers(servicesMock.Object);
        var okResult = result.Should().BeOfType<Ok<IEnumerable<CustomerResponse>>>().Subject;
        
        okResult.Value.Should().HaveCount(2);
        okResult.Value.First().Should().BeEquivalentTo(new CustomerResponse(1, "Pedro", "pedro@test.com"));
    }

    [Fact(DisplayName = "GetCustomerById debe retornar NotFound para ID negativo")]
    public void GetCustomerById_ReturnsNotFound_ForNegativeId()
    {
        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetById(-1)).Returns((Customer?)null);
        
        var result = CustomerEndPoints.GetCustomer(-1, servicesMock.Object);
        
        result.Should().BeOfType<NotFound>();
    }

    [Fact(DisplayName = "GetCustomerById debe retornar NotFound para ID cero")]
    public void GetCustomerById_ReturnsNotFound_ForZeroId()
    {
        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetById(0)).Returns((Customer?)null);
        
        var result = CustomerEndPoints.GetCustomer(0, servicesMock.Object);
        
        result.Should().BeOfType<NotFound>();
    }

    [Fact(DisplayName = "GetAllCustomers debe retornar lista vacía cuando no hay clientes")]
    public void GetAllCustomers_ReturnsEmptyList_WhenNoCustomers()
    {
        var servicesMock = new Mock<ICustomerService>();
        servicesMock.Setup(s => s.GetAll()).Returns(Array.Empty<Customer>());
        
        var result = CustomerEndPoints.GetAllCustomers(servicesMock.Object);
        var okResult = result.Should().BeOfType<Ok<IEnumerable<CustomerResponse>>>().Subject;
        
        okResult.Value.Should().BeEmpty();
    }
}