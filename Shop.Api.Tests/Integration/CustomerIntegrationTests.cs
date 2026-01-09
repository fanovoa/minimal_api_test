

namespace Shop.Api.Tests.Integration;

public class CustomerIntegrationTests : IAsyncLifetime
{
    private CustomWebApplicationFactory _factory = null!;
    private HttpClient _httpClient = null!;

    public async Task InitializeAsync()
    {
        _factory = new CustomWebApplicationFactory();
        _httpClient = _factory.GetHttpClient();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _httpClient?.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact(DisplayName = "GET /customers debe retornar 200 OK con lista de clientes")]
    public async Task GetAllCustomers_ReturnsOkWithList()
    {
        var response = await _httpClient.GetAsync("/customers");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customers = await response.Content.ReadFromJsonAsync<IEnumerable<CustomerResponse>>();
        
        customers.Should().NotBeEmpty();
        customers.Should().NotBeNull();
        customers.Should().AllSatisfy(c =>
        {
            c.Id.Should().BeGreaterThan(0);
            c.Name.Should().NotBeNullOrEmpty();
            c.Email.Should().NotBeNullOrEmpty();
        });
    }

    [Fact(DisplayName = "GET /customers debe validar estructura JSON correcta")]
    public async Task GetAllCustomers_ValidatesJsonStructure()
    {
        var response = await _httpClient.GetAsync("/customers");
        var content = await response.Content.ReadAsStringAsync();
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().Contain("id");
        content.Should().Contain("name");
        content.Should().Contain("email");

    }

    [Fact(DisplayName = "GET /customers/{id} debe retornar 200 OK cuando existe")]
    public async Task GetCustomerById_ReturnsOkWhenExists()
    {
        const int customerId = 1;
        var response = await _httpClient.GetAsync($"/customers/{customerId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact(DisplayName = "GET /customers/{id} valida propiedades del objeto JSON")]
    public async Task GetCustomerById_ValidatesJsonPayload()
    {
        const int customerId = 1;
        var response = await _httpClient.GetAsync($"/customers/{customerId}");
        var customer = await response.Content.ReadFromJsonAsync<CustomerResponse>();

        customer?.Id.Should().BeGreaterThan(0);
        customer?.Id.Should().Be(customerId);
        customer?.Name.Should().NotBeNullOrEmpty();
        customer?.Email.Should().NotBeNullOrEmpty();
        
    }

    [Fact(DisplayName = "GET /customers debe retornar Content-Type correcto")]
    public async Task GetCustomers_ReturnsCorrectContentType()
    {
        var response = await _httpClient.GetAsync("/customers");
        
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        response.Content.Headers.ContentType?.CharSet.Should().Be("utf-8");
    }

    [Fact(DisplayName = "GET /customers/{id} con email debe tener formato válido")]
    public async Task GetCustomerById_ValidatesEmailFormat()
    {
        const int customerId = 1;
        var response = await _httpClient.GetAsync($"/customers/{customerId}");
        var customer = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        
        customer?.Email.Should().Contain("@");
        customer?.Email.Should().MatchRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    [Fact(DisplayName = "GET /customers debe verificar cantidad de clientes precargados")]
    public async Task GetAllCustomers_VerifiesCustomerCount()
    {
        var response = await _httpClient.GetAsync("/customers");
        var customers = await response.Content.ReadFromJsonAsync<List<CustomerResponse>>();
        
        customers.Should().NotBeNull();
        customers!.Count.Should().BeGreaterThan(0);
    }

    [Fact(DisplayName = "GET /customers/{id} debe retornar 404 para ID cero")]
    public async Task GetCustomerById_ReturnsNotFound_ForZeroId()
    {
        const int zeroId = 0;
        var response = await _httpClient.GetAsync($"/customers/{zeroId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "GET /customers/{id} debe retornar 404 para ID inexistente")]
    public async Task GetCustomerById_ReturnsNotFound_ForNonExistentId()
    {
        const int nonExistentId = 99999;
        var response = await _httpClient.GetAsync($"/customers/{nonExistentId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "GET /customers/{id} debe retornar 404 para ID negativo")]
    public async Task GetCustomerById_ReturnsNotFound_ForNegativeId()
    {
        const int negativeId = -5;
        var response = await _httpClient.GetAsync($"/customers/{negativeId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}