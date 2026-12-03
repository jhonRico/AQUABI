
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.Nombre)
            .IsUnique();

        builder.Property(c => c.Descripcion)
            .HasMaxLength(250);

        builder.HasMany(c => c.Productos)
            .WithOne(p => p.Categoria)
            .HasForeignKey(p => p.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Nombre = "Pescados",
                Descripcion = "Pescados congelados para consumo",
                CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Nombre = "Mariscos",
                Descripcion = "Mariscos congelados para consumo",
                CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
);
    }

    
}
