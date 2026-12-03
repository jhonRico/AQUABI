
namespace Core.Domain.Entities;

using Core.Domain.Common;

public class Proveedor : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Identificacion { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
