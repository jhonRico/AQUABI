
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Configurations;

namespace Infrastructure.Persistence;

public class AQUABIDbContext : DbContext
{
    public AQUABIDbContext(DbContextOptions<AQUABIDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }

    public DbSet<Proveedor> Proveedores { get; set; }

    public DbSet<Compra> Compras { get; set; }

    public DbSet<DetalleCompra> DetallesCompra { get; set; }

    public DbSet<Lote> Lotes { get; set; }

    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AQUABIDbContext).Assembly
        );


modelBuilder.Entity<Producto>()
    .HasQueryFilter(p => !p.IsDeleted);

modelBuilder.Entity<Proveedor>()
    .HasQueryFilter(p => !p.IsDeleted);

modelBuilder.Entity<Compra>()
    .HasQueryFilter(c => !c.IsDeleted);

modelBuilder.Entity<DetalleCompra>()
    .HasQueryFilter(d => !d.IsDeleted);

modelBuilder.Entity<Lote>()
    .HasQueryFilter(l => !l.IsDeleted);

modelBuilder.Entity<Categoria>()
    .HasQueryFilter(c => !c.IsDeleted);

    }
}
