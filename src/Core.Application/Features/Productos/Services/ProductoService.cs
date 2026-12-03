using Core.Application.Exceptions;
using Core.Application.Features.Productos.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Features.Productos.Services;

public class ProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CrearProductoAsync(CrearProductoDto dto)
    {
        var productoExistente =
            await _repository.ObtenerPorSkuAsync(dto.SKU);

        if (productoExistente != null)
        {
            throw new BusinessRuleException(
                "Ya existe un producto registrado con ese SKU.");
        }

        var producto = new Producto(
            dto.Nombre,
            dto.SKU,
            dto.PrecioVenta,
            dto.Costo,
            dto.IdCategoria
        );

        await _repository.AgregarAsync(producto);
        await _repository.GuardarCambiosAsync();

        return producto.Id;
    }

    public async Task EliminarProductoAsync(Guid id)
{
    var producto = await _repository.ObtenerPorIdAsync(id);

    if (producto == null)
    {
        throw new NotFoundException(
            "No se encontró el producto que se desea eliminar.");
    }

    producto.MarkAsDeleted();

    await _repository.GuardarCambiosAsync();
}


public async Task<List<Producto>> ObtenerTodosAsync()
{
    return await _repository.ObtenerTodosAsync();
}


}