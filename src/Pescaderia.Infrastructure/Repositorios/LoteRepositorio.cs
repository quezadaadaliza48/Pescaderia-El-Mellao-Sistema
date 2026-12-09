using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

/// <summary>CRUD de lotes y de sus salidas por venta (FIFO, HU-19).</summary>
public class LoteRepositorio : ILoteRepositorio
{
    private readonly AppDbContext _db;
    public LoteRepositorio(AppDbContext db) => _db = db;

    public async Task AgregarAsync(Lote lote, CancellationToken ct = default)
        => await _db.Lotes.AddAsync(lote, ct);

    // Con seguimiento: el caso de uso modifica el lote y guarda con IUnitOfWork.
    public Task<Lote?> ObtenerAsync(int id, CancellationToken ct = default)
        => _db.Lotes.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<EntradaDto>> ListarEntradasRecientesAsync(int cantidad, CancellationToken ct = default)
        => await _db.Lotes.AsNoTracking()
            .OrderByDescending(l => l.FechaEntradaUtc)
            .Take(cantidad)
            .Select(l => new EntradaDto(
                l.Id, l.Codigo, l.Producto!.Nombre,
                l.Suplidor != null ? l.Suplidor.Nombre : "—",
                l.PesoInicialLb, l.CostoPorLibra, l.FechaEntradaUtc))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ExistenciaDto>> ListarExistenciasAsync(CancellationToken ct = default)
        => await _db.Lotes.AsNoTracking()
            .GroupBy(l => new { l.ProductoId, Nombre = l.Producto!.Nombre })
            .OrderBy(g => g.Key.Nombre)
            .Select(g => new ExistenciaDto(g.Key.ProductoId, g.Key.Nombre, g.Sum(x => x.PesoDisponibleLb)))
            .ToListAsync(ct);

    public void Actualizar(Lote lote)
    {
        if (_db.Entry(lote).State == EntityState.Detached) _db.Lotes.Update(lote);
    }

    public void Eliminar(Lote lote) => _db.Lotes.Remove(lote);

    // Con seguimiento; usa el índice (ProductoId, FechaEntradaUtc): lote más antiguo primero.
    public async Task<IReadOnlyList<Lote>> ListarDisponiblesFifoAsync(int productoId, CancellationToken ct = default)
        => await _db.Lotes
            .Where(l => l.ProductoId == productoId && l.PesoDisponibleLb > 0)
            .OrderBy(l => l.FechaEntradaUtc).ThenBy(l => l.Id)
            .ToListAsync(ct);

    public async Task AgregarSalidaAsync(SalidaLote salida, CancellationToken ct = default)
        => await _db.SalidasLote.AddAsync(salida, ct);

    public async Task<IReadOnlyList<SalidaLote>> ListarSalidasDeVentaAsync(int ventaId, CancellationToken ct = default)
        => await _db.SalidasLote
            .Include(s => s.Lote)
            .Where(s => s.VentaId == ventaId)
            .OrderBy(s => s.Id)
            .ToListAsync(ct);
}
