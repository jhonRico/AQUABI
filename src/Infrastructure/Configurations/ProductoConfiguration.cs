
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.SKU)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.SKU)
            .IsUnique();

        builder.Property(p => p.PrecioVenta)
            .HasPrecision(18, 2);

        builder.Property(p => p.Costo)
            .HasPrecision(18, 2);

            builder.HasData(
    new
    {
        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
        Nombre = "Filete de merluza",
        SKU = "PES-001",
        PrecioVenta = 28000m,
        Costo = 20000m,
        IdCategoria = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
        IsDeleted = false
    },
    new
    {
        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
        Nombre = "Salmón",
        SKU = "PES-002",
        PrecioVenta = 45000m,
        Costo = 35000m,
        IdCategoria = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
        IsDeleted = false
    },
    new
    {
        Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
        Nombre = "Camarón",
        SKU = "MAR-001",
        PrecioVenta = 38000m,
        Costo = 28000m,
        IdCategoria = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
        IsDeleted = false
    },
    new
    {
        Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
        Nombre = "Calamar",
        SKU = "MAR-002",
        PrecioVenta = 32000m,
        Costo = 24000m,
        IdCategoria = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
        IsDeleted = false
    }
);


    }
}
