using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

/// <summary>CRUD de reservas (HU-21, HU-22): Agregar, Obtener/Listar, Actualizar y Eliminar.</summary>
public interface IReservaRepositorio
{
    Task AgregarAsync(Reserva reserva, CancellationToken ct = default);
    /// <summary>Con seguimiento de cambios: el caso de uso modifica la reserva y guarda con <see cref="IUnitOfWork"/>.</summary>
    Task<Reserva?> ObtenerAsync(int id, CancellationToken ct = default);
    /// <summary>Reservas más recientes primero; con <paramref name="estado"/> solo las de ese estado.</summary>
    Task<IReadOnlyList<Reserva>> ListarAsync(EstadoReserva? estado, CancellationToken ct = default);
    /// <summary>Libras actualmente reservadas (reservas activas) de un producto.</summary>
    Task<decimal> SumaReservadaAsync(int productoId, CancellationToken ct = default);
    /// <summary>Libras reservadas (reservas activas) de todos los productos que tienen reservas, por Id de producto.</summary>
    Task<IReadOnlyDictionary<int, decimal>> SumasReservadasAsync(CancellationToken ct = default);
    void Actualizar(Reserva reserva);
    void Eliminar(Reserva reserva);
}
