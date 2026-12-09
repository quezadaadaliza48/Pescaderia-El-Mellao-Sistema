using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class SuplidorRepositorio : ISuplidorRepositorio
{
    private readonly AppDbContext _db;
    public SuplidorRepositorio(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Suplidor>> ListarAsync(CancellationToken ct = default)
        => await _db.Suplidores.AsNoTracking().OrderBy(s => s.Nombre).ToListAsync(ct);

    // Con seguimiento: el caso de uso que edita el suplidor (HU-14) guarda con IUnitOfWork.
    public Task<Suplidor?> ObtenerAsync(int id, CancellationToken ct = default)
        => _db.Suplidores.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default)
        => _db.Suplidores.AnyAsync(s => s.Nombre == nombre, ct);

    public Task<bool> TieneLotesAsync(int suplidorId, CancellationToken ct = default)
        => _db.Lotes.AnyAsync(l => l.SuplidorId == suplidorId, ct);

    public async Task AgregarAsync(Suplidor suplidor, CancellationToken ct = default)
        => await _db.Suplidores.AddAsync(suplidor, ct);

    // Si la entidad ya está en seguimiento (se obtuvo con ObtenerAsync), EF detecta sus cambios solo.
    public void Actualizar(Suplidor suplidor)
    {
        if (_db.Entry(suplidor).State == EntityState.Detached) _db.Suplidores.Update(suplidor);
    }

    public void Eliminar(Suplidor suplidor) => _db.Suplidores.Remove(suplidor);
}
