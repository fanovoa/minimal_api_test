# Shop.Api

Minimal API de ejemplo para una tienda en línea que expone recursos de Productos, Clientes y Órdenes. El objetivo es ofrecer una base clara para aprender Minimal APIs en ASP.NET Core y practicar patrones por features con datos en memoria.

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

Aún no se han agregado pruebas automatizadas. Esta sección se ampliará más adelante con pruebas de endpoints y servicios (por ejemplo, usando `WebApplicationFactory` y pruebas de integración).

## Licencia

No se encontró un archivo de licencia en el repositorio. La licencia aún no está definida.
