using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class ReservaRepositorio : IReservaRepositorio
{
    private readonly AppDbContext _db;
    public ReservaRepositorio(AppDbContext db) => _db = db;

    public async Task AgregarAsync(Reserva reserva, CancellationToken ct = default)
        => await _db.Reservas.AddAsync(reserva, ct);

    // Con seguimiento: el caso de uso que cancela la reserva guarda con IUnitOfWork (HU-22).
    public Task<Reserva?> ObtenerAsync(int id, CancellationToken ct = default)
        => _db.Reservas.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Reserva>> ListarAsync(EstadoReserva? estado, CancellationToken ct = default)
    {
        var consulta = _db.Reservas.AsNoTracking();
        if (estado is not null) consulta = consulta.Where(r => r.Estado == estado.Value);
        return await consulta.OrderByDescending(r => r.CreadoUtc).ThenByDescending(r => r.Id).ToListAsync(ct);
    }

    public async Task<decimal> SumaReservadaAsync(int productoId, CancellationToken ct = default)
        => await _db.Reservas.AsNoTracking()
            .Where(r => r.ProductoId == productoId && r.Estado == EstadoReserva.Activa)
            .SumAsync(r => (decimal?)r.PesoLb, ct) ?? 0m;

    public async Task<IReadOnlyDictionary<int, decimal>> SumasReservadasAsync(CancellationToken ct = default)
        => await _db.Reservas.AsNoTracking()
            .Where(r => r.Estado == EstadoReserva.Activa)
            .GroupBy(r => r.ProductoId)
            .Select(g => new { ProductoId = g.Key, Peso = g.Sum(r => r.PesoLb) })
            .ToDictionaryAsync(x => x.ProductoId, x => x.Peso, ct);

    public void Actualizar(Reserva reserva)
    {
        if (_db.Entry(reserva).State == EntityState.Detached) _db.Reservas.Update(reserva);
    }

    public void Eliminar(Reserva reserva) => _db.Reservas.Remove(reserva);
}
