
namespace Core.Domain.Entities;

using Core.Domain.Common;

public class Compra : BaseEntity
{
    public Guid IdProveedor { get; set; }

    public DateTime FechaCompra { get; set; } = DateTime.UtcNow;

    public string NumeroFactura { get; set; } = string.Empty;

    public string Estado { get; set; } = "Registrada";

    public Proveedor? Proveedor { get; set; }

    public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
}
