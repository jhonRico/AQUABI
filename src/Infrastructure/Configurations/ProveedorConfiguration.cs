
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("Proveedores");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Identificacion)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(p => p.Identificacion)
            .IsUnique();

        builder.Property(p => p.Telefono)
            .HasMaxLength(20);

        builder.Property(p => p.Correo)
            .HasMaxLength(150);

        builder.Property(p => p.Direccion)
            .HasMaxLength(250);

        builder.HasMany(p => p.Compras)
            .WithOne(c => c.Proveedor)
            .HasForeignKey(c => c.IdProveedor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
