using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly AppDbContext _db;
    public ProductoRepositorio(AppDbContext db) => _db = db;

    // Lecturas sin seguimiento de cambios: más rápidas y con menos memoria.
    public async Task<IReadOnlyList<Producto>> ListarAsync(CancellationToken ct = default)
        => await _db.Productos.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync(ct);

    // Con seguimiento: los casos de uso que modifican el producto (HU-03) guardan con IUnitOfWork.
    public Task<Producto?> ObtenerAsync(int id, CancellationToken ct = default)
        => _db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AgregarAsync(Producto producto, CancellationToken ct = default)
        => await _db.Productos.AddAsync(producto, ct);

    // Si la entidad ya está en seguimiento (se obtuvo con ObtenerAsync), EF detecta sus cambios solo.
    public void Actualizar(Producto producto)
    {
        if (_db.Entry(producto).State == EntityState.Detached) _db.Productos.Update(producto);
    }

    public void Eliminar(Producto producto) => _db.Productos.Remove(producto);
}
