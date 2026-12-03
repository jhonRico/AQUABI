using Presentation.API.Middleware;
using Infrastructure;
using Core.Application.Exceptions;
using Core.Application.Features.Productos.Services;
using Core.Application.Features.Productos.DTOs;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registro de servicios
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ProductoService>();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configuración de la API
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/prueba-error", () =>
{
    throw new NotFoundException("Producto de prueba no encontrado.");
});

app.MapPost("/productos", async (
    CrearProductoDto dto,
    ProductoService service) =>
{
    var id = await service.CrearProductoAsync(dto);

    return Results.Created(
        $"/productos/{id}",
        new { id }
    );
});

app.MapDelete("/productos/{id:guid}", async (
    Guid id,
    ProductoService service) =>
{
    await service.EliminarProductoAsync(id);

    return Results.NoContent();
});


app.MapGet("/productos", async (ProductoService service) =>
{
    var productos = await service.ObtenerTodosAsync();

    return Results.Ok(productos);
});


app.Run();