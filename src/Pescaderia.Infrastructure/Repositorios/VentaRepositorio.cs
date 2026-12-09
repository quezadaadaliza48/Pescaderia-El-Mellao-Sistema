using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class VentaRepositorio : IVentaRepositorio
{
    private readonly AppDbContext _db;
    public VentaRepositorio(AppDbContext db) => _db = db;

    public async Task AgregarAsync(Venta venta, CancellationToken ct = default)
        => await _db.Ventas.AddAsync(venta, ct);

    public Task<Venta?> ObtenerAsync(int id, CancellationToken ct = default)
        => _db.Ventas.AsNoTracking().Include(v => v.Detalles).FirstOrDefaultAsync(v => v.Id == id, ct);

    // Con seguimiento: la devolución modifica la venta y se guarda con IUnitOfWork (la auditoría ve el cambio campo por campo).
    public Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default)
        => _db.Ventas.Include(v => v.Detalles).FirstOrDefaultAsync(v => v.Id == id, ct);

    public void Actualizar(Venta venta)
    {
        if (_db.Entry(venta).State == EntityState.Detached) _db.Ventas.Update(venta);
    }

    public async Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
        => await _db.Ventas.AsNoTracking()
            .Include(v => v.Detalles)
            .Where(v => v.FechaUtc >= desdeUtc && v.FechaUtc < hastaUtc)
            .OrderBy(v => v.FechaUtc)
            .ToListAsync(ct);
}
