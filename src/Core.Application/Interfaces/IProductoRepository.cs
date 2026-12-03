using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IProductoRepository
{
    Task<Producto?> ObtenerPorSkuAsync(string sku);

    Task<Producto?> ObtenerPorIdAsync(Guid id);

    Task AgregarAsync(Producto producto);
    Task<List<Producto>> ObtenerTodosAsync();

    Task GuardarCambiosAsync();
}