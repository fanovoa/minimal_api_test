using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI nativo
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // JSON
    app.MapScalarApiReference();    // UI moderna
}

app.UseHttpsRedirection();

app.MapGet("/", () => "Shop API is running!");

app.Run();

public partial class Program { }