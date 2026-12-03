
namespace Core.Domain.Entities;

using Core.Domain.Common;

public class Lote : BaseEntity
{
    public Guid IdDetalleCompra { get; set; }

    public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;

    public DateTime FechaVencimiento { get; set; }

    public decimal CantidadInicial { get; set; }

    public decimal CantidadDisponible { get; set; }

    public decimal CostoUnitario { get; set; }

    public string Estado { get; set; } = "Disponible";

    public DetalleCompra? DetalleCompra { get; set; }
}
