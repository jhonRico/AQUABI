using Core.Application.Interfaces;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AQUABIDbContext _context;

    public ProductoRepository(AQUABIDbContext context)
    {
        _context = context;
    }


public async Task<Producto?> ObtenerPorSkuAsync(string sku)
{
    return await _context.Productos
        .AsNoTracking()
        .FirstOrDefaultAsync(p => p.SKU == sku);
}

public async Task<List<Producto>> ObtenerTodosAsync()
{
    return await _context.Productos
        .AsNoTracking()
        .ToListAsync();
}



    public async Task<Producto?> ObtenerPorIdAsync(Guid id)
    {
        return await _context.Productos
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AgregarAsync(Producto producto)
    {
        await _context.Productos.AddAsync(producto);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}