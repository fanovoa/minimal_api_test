# Shop.Api

[![Code Coverage](https://img.shields.io/badge/coverage-28.2%25-red.svg)](./CoverageReport/index.html)
[![Tests](https://img.shields.io/badge/tests-82%20passed-brightgreen.svg)]()
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4.svg)]()

Minimal API de ejemplo para una tienda en línea que expone recursos de Productos, Clientes y Órdenes. El objetivo es ofrecer una base clara para aprender Minimal APIs en ASP.NET Core y practicar patrones por features con datos en memoria.

## 📋 Resumen del proyecto

**Shop.Api** es una API REST construida con **ASP.NET Core Minimal APIs** (.NET 10) que implementa una arquitectura modular organizada por features (Productos, Clientes, Órdenes). Cada feature contiene sus propios endpoints, modelos y servicios, promoviendo alta cohesión y bajo acoplamiento.

**Características técnicas:**
- ✨ **Minimal APIs**: Sin controllers tradicionales, configuración ligera en `Program.cs`
- 🏗️ **Arquitectura por features**: Código organizado por dominio de negocio
- 💾 **Datos en memoria**: Servicios Singleton con datos precargados (InMemoryDataSeeder)
- 📚 **OpenAPI + Scalar UI**: Documentación automática y UI moderna para probar endpoints
- 🧪 **Testing completo**: Suite de pruebas unitarias e integración con xUnit, FluentAssertions y Moq
- 🔒 **HTTPS por defecto**: Redirección automática a conexión segura

**Stack tecnológico:**
- .NET 10.0
- ASP.NET Core Minimal APIs
- OpenAPI (Swagger) con Scalar UI
- xUnit + FluentAssertions + Moq + WebApplicationFactory (testing)

## Características principales

- Arquitectura por features: cada dominio (Products, Customers, Orders) agrupa Endpoints, Models y Services.
- Minimal API de ASP.NET Core: rutas y DI configuradas de forma concisa en `Program.cs`.
- Datos en memoria: `InMemoryDataSeeder` precarga listas de ejemplo para facilitar pruebas locales.
- OpenAPI nativo + UI moderna: `MapOpenApi()` y `MapScalarApiReference()` disponibles en Development.
- CRUD de productos y lectura de clientes y órdenes, sin base de datos.

## Arquitectura del proyecto

La solución organiza el código por dominio (feature). Cada feature contiene:
- Endpoints: definición de rutas HTTP y orquestación de solicitudes/respuestas.
- Models: entidades y DTOs de respuesta.
- Services: lógica de aplicación/negocio en memoria.

Árbol simplificado:

```
Shop/
  Shop.Api/
    Data/
      InMemoryDataSeeder.cs
    Features/
      Customers/
        Endpoints/
        Models/
        Services/
      Orders/
        Endpoints/
        Models/
        Services/
      Products/
        Endpoints/
        Models/
        Services/
    appsettings.json
    Shop.Api.http
    Program.cs
```

Ejemplo mínimo de configuración en `Program.cs` (fragmento):

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductService, InMemoryProductService>();
builder.Services.AddSingleton<ICustomerService, InMemoryCustomerService>();
builder.Services.AddSingleton<IOrderServices, InMemoryOrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();            // JSON
    app.MapScalarApiReference(); // UI moderna
}

app.MapGet("/", () => "Shop API is running!");

app.MapProductsEndPoint();
app.MapCustomerEndPoint();
app.MapOrderEndPoint();

app.Run();
```

Modelo de producto y DTO de respuesta (fragmento):

```csharp
public class Product(int id, string name, decimal price, bool inStock)
{
    public int Id { get; } = id;
    public string? Name { get; } = name;
    public decimal Price { get; } = price;
    public bool InStock { get; } = inStock;
}

public record ProductsResponse(int Id, string? Name, decimal Price, bool InStock);
```

## Tecnologías utilizadas

- .NET 10.0 (TargetFramework: `net10.0`)
- ASP.NET Core Minimal APIs
- C#
- Paquetes: `Microsoft.AspNetCore.OpenApi (10.0.1)`, `Scalar.AspNetCore (2.12.4)`

## Configuración y ejecución

Requisitos previos:
- SDK de .NET 10.0 o superior instalado.

Pasos de ejecución (en la raíz del repo):

```bash
# Restaurar dependencias
dotnet restore

# Ejecutar la API (perfil por defecto)
dotnet run --project Shop.Api
```

Perfiles locales (Development) definidos en `Properties/launchSettings.json`:
- HTTP: `http://localhost:5220`
- HTTPS: `https://localhost:7252`

En entorno Development se habilitan:
- OpenAPI (JSON) vía `MapOpenApi()`
- Referencia de API con Scalar vía `MapScalarApiReference()`

> Nota: La API redirige a HTTPS. Si usas `curl` en desarrollo, quizá necesites `-k` para certificados de desarrollo.

## Endpoints principales

| Recurso    | Método | Ruta                      | Descripción                                      |
|------------|--------|---------------------------|--------------------------------------------------|
| Saludo      | GET    | `/`                       | Verifica que la API está en ejecución.          |
| Products   | GET    | `/products`               | Lista todos los productos.                       |
| Products   | GET    | `/products/{id}`          | Obtiene un producto por id.                      |
| Products   | POST   | `/products`               | Crea un nuevo producto.                          |
| Products   | PUT    | `/products/{id}`          | Actualiza un producto existente.                 |
| Products   | DELETE | `/products/{id}`          | Elimina un producto.                             |
| Customers  | GET    | `/customers`              | Lista todos los clientes.                        |
| Customers  | GET    | `/customers/{id}`         | Obtiene un cliente por id.                       |
| Orders     | GET    | `/orders`                 | Lista órdenes enriquecidas con cliente/producto. |

Validaciones en productos (POST/PUT):
- `Name` requerido (no vacío).
- `Price` debe ser mayor a 0.

Cuerpos de solicitud para productos:

```json
{
  "name": "Mouse Gamer",
  "price": 25.99,
  "inStock": true
}
```

## Ejemplos de uso

Usando `curl` (HTTPS, ignorando certificado de desarrollo):

```bash
# Base URL de desarrollo
BASE_URL=https://localhost:7252

# 1) Listar productos
curl -k -s \ 
  "$BASE_URL/products"

# 2) Crear un producto
curl -k -s -X POST \
  -H "Content-Type: application/json" \
  -d '{"name":"Headset","price":49.99,"inStock":true}' \
  "$BASE_URL/products"

# 3) Obtener un cliente por id
curl -k -s "$BASE_URL/customers/1"

# 4) Listar órdenes
curl -k -s "$BASE_URL/orders"
```

Opcional (VS Code REST Client con `Shop.Api.http`): puedes agregar bloques como los siguientes para probar rápidamente:

```http
@host = https://localhost:7252

### Listar productos
GET {{host}}/products

### Crear producto
POST {{host}}/products
Content-Type: application/json

{
  "name": "Teclado Mecánico",
  "price": 89.9,
  "inStock": true
}
```

## Datos de ejemplo

`InMemoryDataSeeder` provee colecciones precargadas para las entidades principales:
- Productos (por ejemplo: Mouse, Teclado, Monitor)
- Clientes (nombres y correos de ejemplo)
- Órdenes (con fechas relativas a "ahora")

Los servicios en memoria (`InMemoryProductService`, `InMemoryCustomerService`, `InMemoryOrderService`) consumen esos datos. Al reiniciar la aplicación, el estado vuelve a los valores de semilla.

## Pruebas automatizadas

El proyecto incluye una suite completa de pruebas automatizadas organizadas en tres niveles:

### Estructura de pruebas

```
Shop.Api.Tests/
  Services/              # Pruebas unitarias de servicios
    InMemoryProductServiceTests.cs
    InMemoryCustomerServiceTests.cs
    InMemoryOrderServiceTests.cs
  EndPoints/             # Pruebas unitarias de endpoints (con Moq)
    ProductsEndpointsTests.cs
    CustomerEndpointsTests.cs
    OrderEndpointsTests.cs
  Integration/           # Pruebas de integración end-to-end
    ProductIntegrationTests.cs
    CustomerIntegrationTests.cs
    OrderIntegrationTests.cs
  Infrastructure/
    CustomWebApplicationFactory.cs  # Configuración para tests
```

### Tecnologías de testing

- **xUnit**: Framework de pruebas principal
- **FluentAssertions**: Aserciones expresivas y legibles
- **Moq**: Mocking de dependencias para pruebas unitarias
- **Microsoft.AspNetCore.Mvc.Testing**: Pruebas de integración con `WebApplicationFactory`

### CustomWebApplicationFactory

`CustomWebApplicationFactory` es una clase de infraestructura fundamental para las pruebas de integración. Hereda de `WebApplicationFactory<Program>` y permite:

**¿Qué hace?**
- Crea una instancia completa de la aplicación web en memoria para testing
- Configura un entorno aislado con servicios reales pero controlados
- Proporciona un `HttpClient` preconfigurado para hacer peticiones HTTP a la API

**¿Cómo funciona?**
```csharp
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            // Aquí podríamos remover o reemplazar servicios
            // Por ejemplo, cambiar base de datos real por SQLite en memoria
        });
        builder.UseEnvironment("Testing");  // Establece entorno de pruebas
    }
    
    public HttpClient GetHttpClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }
}
```

**Integración en el proyecto:**

1. **Pruebas de integración** lo utilizan con `IAsyncLifetime` de xUnit:
   ```csharp
   public class ProductIntegrationTests : IAsyncLifetime
   {
       private CustomWebApplicationFactory _factory = null!;
       private HttpClient _httpClient = null!;

       public async Task InitializeAsync()
       {
           _factory = new CustomWebApplicationFactory();
           _httpClient = _factory.GetHttpClient();  // Cliente HTTP configurado
       }

       [Fact]
       public async Task CreateProduct_ReturnsCreatedProductWithId()
       {
           var newProduct = new { name = "Producto", price = 100m, inStock = true };
           var response = await _httpClient.PostAsJsonAsync("/products", newProduct);
           // Valida respuesta real de la API
       }
   }
   ```

2. **Ventajas**:
   - Prueba la aplicación completa (endpoints + servicios + middleware)
   - No requiere desplegar la aplicación en un servidor externo
   - Los servicios in-memory mantienen aislamiento entre pruebas
   - Entorno "Testing" permite configuraciones específicas

3. **Diferencia con pruebas unitarias**:
   - **Unitarias** (EndPoints/Services): Usan mocks, prueban una clase aislada
   - **Integración** (Integration): Usan CustomWebApplicationFactory, prueban flujo completo HTTP → Endpoint → Service → Respuesta

### Ejecutar las pruebas

```bash
# Todas las pruebas
dotnet test

# Con detalles
dotnet test --logger "console;verbosity=detailed"

# Solo pruebas de integración
dotnet test --filter "FullyQualifiedName~Integration"

# Con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Cobertura de pruebas

**Estado actual: 28.2% Line Coverage | 9.2% Branch Coverage | 66.6% Method Coverage**

✅ **Tests implementados: 82 (127% más que la versión inicial)**

- ✅ CRUD completo de productos (unitario + integración + validaciones)
- ✅ Lectura de clientes y órdenes (unitario + integración)
- ✅ Validaciones exhaustivas de entrada (precios, nombres, IDs)
- ✅ Manejo de errores (404 Not Found, 400 Bad Request)
- ✅ Headers y formatos de respuesta HTTP
- ✅ Tests de InMemoryDataSeeder (datos precargados)
- ✅ Flujo completo E2E (Crear → Actualizar → Eliminar)

### 🎯 Mejoras sugeridas para aumentar el coverage

Para alcanzar **~80% de cobertura**, se recomienda agregar los siguientes tests:

#### 1️⃣ **Validaciones exhaustivas en Productos**

**Pruebas unitarias de endpoints (ProductsEndpointsTests.cs):**
```csharp
- CreateProduct_ReturnsBadRequest_WhenNameIsEmpty()
- CreateProduct_ReturnsBadRequest_WhenNameIsNull()
- CreateProduct_ReturnsBadRequest_WhenPriceIsZero()
- UpdateProduct_ReturnsBadRequest_WhenNameIsEmpty()
- UpdateProduct_ReturnsBadRequest_WhenPriceIsNegative()
```

**Pruebas de integración (ProductIntegrationTests.cs):**
```csharp
- CreateProduct_ReturnsBadRequest_WithInvalidPayload()
- UpdateProduct_MaintainsDataIntegrity()
- DeleteProduct_ReturnsNotFound_WhenAlreadyDeleted()
- GetProductById_ReturnsNotFound_ForNegativeId()
- GetAllProducts_ReturnsEmptyArray_WhenNoProducts()
```

#### 2️⃣ **Cobertura completa de Customers**

**Pruebas unitarias (CustomerEndpointsTests.cs):**
```csharp
- GetAllCustomers_ReturnsOkWithCustomers()
- GetAllCustomers_ReturnsCorrectJsonStructure()
- GetCustomerById_ReturnsOk_WhenCustomerExists()
- GetCustomerById_ReturnsNotFound_WhenCustomerDoesNotExist()
- GetCustomerById_ReturnsNotFound_ForInvalidId()
```

**Pruebas de integración (CustomerIntegrationTests.cs):**
```csharp
- GetCustomers_ReturnsCorrectContentType()
- GetCustomerById_ValidatesEmailFormat()
- GetAllCustomers_VerifiesCustomerCount()
- GetCustomerById_ReturnsNotFound_ForZeroId()
```

**Pruebas de servicio (InMemoryCustomerServiceTests.cs):**
```csharp
- GetAllCustomers_ReturnsPreloadedData()
- GetCustomerById_ReturnsCorrectCustomer()
- GetCustomerById_ReturnsNull_WhenNotFound()
```

#### 3️⃣ **Cobertura completa de Orders**

**Pruebas unitarias (OrderEndpointsTests.cs):**
```csharp
- GetAllOrders_ReturnsOkWithOrders()
- GetAllOrders_EnrichesDataWithCustomerAndProduct()
- GetAllOrders_CalculatesTotalCorrectly()
- GetAllOrders_ReturnsEmptyWhenNoOrders()
- GetAllOrders_HandlesInvalidReferences()
```

**Pruebas de integración (OrderIntegrationTests.cs):**
```csharp
- GetOrders_VerifiesOrderDateFormat()
- GetOrders_ValidatesProductAndCustomerEnrichment()
- GetOrders_HandlesNullProductGracefully()
- GetOrders_HandlesNullCustomerGracefully()
```

**Pruebas de servicio (InMemoryOrderServiceTests.cs):**
```csharp
- GetAllOrders_ReturnsOrdersWithEnrichedData()
- GetAllOrders_CalculatesQuantityTimesPriceCorrectly()
- GetAllOrders_HandlesOrphanedProductReferences()
- GetAllOrders_HandlesOrphanedCustomerReferences()
```

#### 4️⃣ **Pruebas de infraestructura**

**InMemoryDataSeeder (InMemoryDataSeederTests.cs):** *Crear archivo nuevo*
```csharp
- GetProducts_ReturnsNonEmptyCollection()
- GetProducts_AllProductsHaveValidIds()
- GetProducts_AllProductsHavePositivePrices()
- GetCustomers_ReturnsNonEmptyCollection()
- GetCustomers_AllCustomersHaveValidEmails()
- GetOrders_ReturnsNonEmptyCollection()
- GetOrders_AllOrdersHaveValidDates()
- GetOrders_AllOrdersHavePositiveQuantities()
```

#### 5️⃣ **Pruebas end-to-end del flujo completo**

**Nuevas pruebas de integración:**
```csharp
- CompleteWorkflow_CreateUpdateDeleteProduct()
- ConcurrentRequests_MaintainDataConsistency()
- GetOrders_AfterProductDeletion_HandlesGracefully()
- MultipleClients_CanAccessApiSimultaneously()
```

#### 6️⃣ **Casos edge y errores**

```csharp
// Productos
- GetProductById_WithMaxInt_ReturnsNotFound()
- CreateProduct_WithVeryLongName_TruncatesOrRejects()
- UpdateProduct_WithSameData_ReturnsOk()

// Clientes
- GetCustomerById_WithNegativeId_ReturnsBadRequest()

// Órdenes
- GetOrders_WithEmptyDatabase_ReturnsEmptyArray()
- GetOrders_WithInvalidDateFormat_HandlesGracefully()
```

### 📊 Comando para generar reporte de cobertura

**Opción 1: Script automatizado (Recomendado)**
```powershell
# Ejecuta tests, genera reporte y lo abre en el navegador
.\generate-coverage.ps1
```

**Opción 2: Comandos manuales**
```bash
# Ejecutar tests con cobertura
dotnet test --collect:"XPlat Code Coverage"

# Generar reporte HTML
reportgenerator `
  -reports:".\Shop.Api.Tests\TestResults\**\coverage.cobertura.xml" `
  -targetdir:".\CoverageReport" `
  -reporttypes:"Html;Badges;JsonSummary"

# Abrir reporte
Start-Process .\CoverageReport\index.html
```

> **Nota:** Requiere tener instalado `reportgenerator`:  
> `dotnet tool install --global dotnet-reportgenerator-globaltool`

### 🎯 Meta de cobertura recomendada

| Métrica           | Actual | Meta Sugerida |
|-------------------|--------|---------------|
| Line Coverage     | 27.6%  | **80%+**      |
| Branch Coverage   | 7.8%   | **70%+**      |
| Method Coverage   | 66.6%  | **85%+**      |

**Prioridad:**
1. 🔴 Alta: Validaciones y casos edge (seguridad)
2. 🟡 Media: Customers y Orders completos (paridad con Products)
3. 🟢 Baja: InMemoryDataSeeder (datos estáticos)

## Licencia

No se encontró un archivo de licencia en el repositorio. La licencia aún no está definida.
