
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class LoteConfiguration : IEntityTypeConfiguration<Lote>
{
    public void Configure(EntityTypeBuilder<Lote> builder)
    {
        builder.ToTable("Lotes");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.FechaVencimiento)
            .IsRequired();

        builder.Property(l => l.CantidadInicial)
            .HasPrecision(18, 3);

        builder.Property(l => l.CantidadDisponible)
            .HasPrecision(18, 3);

        builder.Property(l => l.CostoUnitario)
            .HasPrecision(18, 2);

        builder.Property(l => l.Estado)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasOne(l => l.DetalleCompra)
            .WithMany(d => d.Lotes)
            .HasForeignKey(l => l.IdDetalleCompra)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
