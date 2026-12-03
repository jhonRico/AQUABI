namespace Core.Application.Features.Productos.DTOs;

public class CrearProductoDto
{
    public string Nombre { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public decimal PrecioVenta { get; set; }

    public decimal Costo { get; set; }

    public Guid IdCategoria { get; set; }
}