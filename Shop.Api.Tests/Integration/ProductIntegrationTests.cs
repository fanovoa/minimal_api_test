using System.Net;

namespace Shop.Api.Tests.Integration;

public class ProductIntegrationTests : IAsyncLifetime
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
  
    [Fact(DisplayName = "POST /products retorna el producto creado con ID asignado")]
    public async Task CreateProduct_ReturnsCreatedProductWithId()
    {
        var newProduct = new { name ="Producto prueba", price = 100m, inStock = true };
        var response = await _httpClient.PostAsJsonAsync("/products", newProduct);
        var createdProduct = await response.Content.ReadFromJsonAsync<ProductsResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        createdProduct.Should().NotBeNull();
        createdProduct?.Id.Should().BeGreaterThan(0);
        createdProduct?.Name.Should().Be(newProduct.name);
        createdProduct?.Price.Should().Be(newProduct.price);
        createdProduct?.InStock.Should().Be(newProduct.inStock);
        
    }
    
    [Fact(DisplayName = "POST /products valida payload JSON correcto")]
    public async Task CreateProduct_ValidatesJsonPayload()
    {
        var newProduct = new { name ="Producto prueba", price = 100m, inStock = true };
        var response = await _httpClient.PostAsJsonAsync("/products", newProduct);
        var content = await response.Content.ReadAsStringAsync();
        
        content.Should().Contain("id");
        content.Should().Contain("name");
        content.Should().Contain("price");
        content.Should().Contain("inStock");
    }

    [Fact(DisplayName = "PUT /products/{id} debe retornar 200 OK cuando actualiza correctamente")]
    public async Task UpdateProduct_ReturnsOkWhenSuccessful()
    {
        const int productId = 1;
        var updatedProduct = new { name ="Producto actualizado", price = 100m, inStock = true };
        var response = await _httpClient.PutAsJsonAsync($"/products/{productId}", updatedProduct);
        var updated = await response.Content.ReadFromJsonAsync<ProductsResponse>();
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        updated?.Id.Should().BeGreaterThan(0);
        updated?.Name.Should().Be(updatedProduct.name);
        updated?.Price.Should().Be(updatedProduct.price);
        updated?.InStock.Should().Be(updatedProduct.inStock);
        
    }

    [Fact(DisplayName = "PUT /products/{id} debe retornar 404 cuando el producto no existe")]
    public async Task UpdateProduct_ReturnsNotFoundWhenDoesNotExist()
    {
        const int productId = 999;
        var updatedProduct = new { name ="Producto no encontrado", price = 100m, inStock = true };
        var response = await _httpClient.PutAsJsonAsync($"/products/{productId}", updatedProduct);
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "DELETE /products/{id} debe retornar 204 No Content")]
    public async Task DeleteProduct_ReturnsNoContent()
    {
        const int productId = 1;
        var response = await _httpClient.DeleteAsync($"/products/{productId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Content.Headers.ContentLength.Should().Be(0);
    }
    [Fact(DisplayName = "GET /products retorna headers correctos")]
    public async Task GetAllProducts_ReturnsCorrectHeaders()
    {
        var response = await _httpClient.GetAsync("/products");
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentLength.Should().BeGreaterThan(0);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        
    }

    [Fact(DisplayName = "POST /products con nombre vacío debe retornar 400 Bad Request")]
    public async Task CreateProduct_ReturnsBadRequest_WhenNameIsEmpty()
    {
        var invalidProduct = new { name = "", price = 100m, inStock = true };
        var response = await _httpClient.PostAsJsonAsync("/products", invalidProduct);
        
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Name is required");
    }

    [Fact(DisplayName = "POST /products con precio cero debe retornar 400 Bad Request")]
    public async Task CreateProduct_ReturnsBadRequest_WhenPriceIsZero()
    {
        var invalidProduct = new { name = "Producto", price = 0m, inStock = true };
        var response = await _httpClient.PostAsJsonAsync("/products", invalidProduct);
        
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Price must be greater than 0");
    }

    [Fact(DisplayName = "POST /products con precio negativo debe retornar 400 Bad Request")]
    public async Task CreateProduct_ReturnsBadRequest_WhenPriceIsNegative()
    {
        var invalidProduct = new { name = "Producto", price = -50m, inStock = true };
        var response = await _httpClient.PostAsJsonAsync("/products", invalidProduct);
        
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact(DisplayName = "GET /products/{id} con ID negativo debe retornar 404 Not Found")]
    public async Task GetProductById_ReturnsNotFound_ForNegativeId()
    {
        const int negativeId = -1;
        var response = await _httpClient.GetAsync($"/products/{negativeId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "DELETE /products/{id} debe retornar 404 cuando el producto no existe")]
    public async Task DeleteProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        const int nonExistentId = 99999;
        var response = await _httpClient.DeleteAsync($"/products/{nonExistentId}");
        
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "PUT /products/{id} con nombre vacío debe retornar 400 Bad Request")]
    public async Task UpdateProduct_ReturnsBadRequest_WhenNameIsEmpty()
    {
        const int productId = 1;
        var invalidUpdate = new { name = "", price = 100m, inStock = true };
        var response = await _httpClient.PutAsJsonAsync($"/products/{productId}", invalidUpdate);
        
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Name is required");
    }

    [Fact(DisplayName = "Flujo completo: Crear, Actualizar y Eliminar producto")]
    public async Task CompleteWorkflow_CreateUpdateDeleteProduct()
    {
        // 1. Crear producto
        var newProduct = new { name = "Producto Temporal", price = 50m, inStock = true };
        var createResponse = await _httpClient.PostAsJsonAsync("/products", newProduct);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductsResponse>();
        var productId = created!.Id;

        // 2. Verificar que existe
        var getResponse = await _httpClient.GetAsync($"/products/{productId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Actualizar
        var updateData = new { name = "Producto Actualizado", price = 75m, inStock = false };
        var updateResponse = await _httpClient.PutAsJsonAsync($"/products/{productId}", updateData);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductsResponse>();
        updated!.Name.Should().Be("Producto Actualizado");
        updated.Price.Should().Be(75m);

        // 4. Eliminar
        var deleteResponse = await _httpClient.DeleteAsync($"/products/{productId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 5. Verificar que ya no existe
        var verifyResponse = await _httpClient.GetAsync($"/products/{productId}");
        verifyResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}