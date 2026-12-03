
namespace Core.Domain.Entities;

using Core.Domain.Common;

public class Producto : BaseEntity
{

private Producto()
{
}

public Producto(
    string nombre,
    string sku,
    decimal precioVenta,
    decimal costo,
    Guid idCategoria)
{
    if (string.IsNullOrWhiteSpace(nombre))
        throw new InvalidOperationException("El nombre del producto es obligatorio.");

    if (string.IsNullOrWhiteSpace(sku))
        throw new InvalidOperationException("El SKU del producto es obligatorio.");

    if (idCategoria == Guid.Empty)
        throw new InvalidOperationException("El producto debe tener una categoría válida.");

    ActualizarPrecios(precioVenta, costo);

    Nombre = nombre;
    SKU = sku;
    IdCategoria = idCategoria;
}

public string Nombre { get; private set; } = string.Empty;

public string SKU { get; private set; } = string.Empty;

//con el private lo que hacemos es que no los deje modificar solo esta entidad es la qie puede modificarlo
    public decimal PrecioVenta { get; private set; }

    public decimal Costo { get; private set; }

    public Guid IdCategoria { get; set; }

    public Categoria Categoria { get; set; } = null!;

    public ICollection<DetalleCompra> DetallesCompra { get; set; } = new List<DetalleCompra>();
    
    public void ActualizarPrecios(decimal precioVenta, decimal costo)
{
    if (precioVenta <= 0)
    {
        throw new InvalidOperationException(
            "El precio de venta debe ser mayor que cero.");
    }

    if (costo < 0)
    {
        throw new InvalidOperationException(
            "El costo del producto no puede ser negativo.");
    }

    PrecioVenta = precioVenta;
    Costo = costo;
}

}
