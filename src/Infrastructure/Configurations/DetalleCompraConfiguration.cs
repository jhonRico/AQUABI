
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class DetalleCompraConfiguration : IEntityTypeConfiguration<DetalleCompra>
{
    public void Configure(EntityTypeBuilder<DetalleCompra> builder)
    {
        builder.ToTable("DetallesCompra");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Cantidad)
            .HasPrecision(18, 3);

        builder.Property(d => d.CostoUnitario)
            .HasPrecision(18, 2);

        builder.Property(d => d.Subtotal)
            .HasPrecision(18, 2);

        builder.HasOne(d => d.Compra)
            .WithMany(c => c.Detalles)
            .HasForeignKey(d => d.IdCompra)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Producto)
            .WithMany(p => p.DetallesCompra)
            .HasForeignKey(d => d.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Lotes)
            .WithOne(l => l.DetalleCompra)
            .HasForeignKey(l => l.IdDetalleCompra)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
