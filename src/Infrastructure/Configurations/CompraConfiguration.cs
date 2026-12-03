
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CompraConfiguration : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> builder)
    {
        builder.ToTable("Compras");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.NumeroFactura)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(c => c.NumeroFactura)
            .IsUnique();

        builder.Property(c => c.Estado)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasOne(c => c.Proveedor)
            .WithMany(p => p.Compras)
            .HasForeignKey(c => c.IdProveedor)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Detalles)
            .WithOne(d => d.Compra)
            .HasForeignKey(d => d.IdCompra)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
