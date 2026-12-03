
namespace Core.Domain.Entities;

using Core.Domain.Common;

public class DetalleCompra : BaseEntity
{
    public Guid IdCompra { get; set; }

    public Guid IdProducto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal CostoUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public Compra? Compra { get; set; }

    public Producto? Producto { get; set; }

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
}
