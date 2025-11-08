using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiMicroservicio.Models;

var builder = WebApplication.CreateBuilder(args);

// Agregamos los servicios necesarios
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Activar Swagger (documentación automática)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoint básico de prueba
app.MapGet("/", () => "¡Hola desde tu microservicio en .NET en Ubuntu!");

// Endpoint tipo API con parámetro
app.MapGet("/saludo/{nombre}", (string nombre) =>
{
    return $"Hola, {nombre}! Bienvenido a tu microservicio en .NET.";
});

List<Producto> productos = new()
{
    new Producto { Id = 1, Nombre = "Manzana", Precio = 1.2m },
    new Producto { Id = 2, Nombre = "Banana", Precio = 0.8m }
};

app.MapGet("/productos", () => productos);
app.MapGet("/productos/{id}", (int id) =>
    productos.FirstOrDefault(p => p.Id == id)
        is Producto p ? Results.Ok(p) : Results.NotFound());
app.MapPost("/productos", (Producto nuevo) =>
{
    nuevo.Id = productos.Max(p => p.Id) + 1;
    productos.Add(nuevo);
    return Results.Created($"/productos/{nuevo.Id}", nuevo);
});


app.Run();

