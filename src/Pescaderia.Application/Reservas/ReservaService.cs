using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Reservas;

/// <summary>
/// Reservas de producto para clientes (HU-21) y su cancelación con motivo (HU-22).
/// Regla: disponible para reservar = existencia en lotes − peso ya reservado (RF-02). Nunca se reserva más
/// de lo disponible, así que el inventario reservado jamás queda en negativo.
/// </summary>
public class ReservaService
{
    private readonly IReservaRepositorio _reservas;
    private readonly IProductoRepositorio _productos;
    private readonly ILoteRepositorio _lotes;
    private readonly IUnitOfWork _uow;

    public ReservaService(IReservaRepositorio reservas, IProductoRepositorio productos, ILoteRepositorio lotes, IUnitOfWork uow)
    {
        _reservas = reservas;
        _productos = productos;
        _lotes = lotes;
        _uow = uow;
    }

    /// <summary>Convierte la fecha recibida a UTC: sin zona horaria se interpreta como hora local del servidor.</summary>
    public static DateTime AUtc(DateTime fecha) => fecha.Kind switch
    {
        DateTimeKind.Utc => fecha,
        DateTimeKind.Local => fecha.ToUniversalTime(),
        _ => TimeZoneInfo.ConvertTimeToUtc(fecha, TimeZoneInfo.Local)
    };

    /// <summary>
    /// Registra una reserva activa si hay inventario disponible, el teléfono tiene los 10 dígitos (sin guiones),
    /// la fecha de retiro es futura y cae dentro del horario de 8:00 a. m. a 6:00 p. m. (HU-21).
    /// </summary>
    public async Task<ReservaDto> CrearAsync(int usuarioId, string usuarioNombre, int productoId, string cliente,
        string? telefono, decimal pesoLb, DateTime fechaRetiroUtc, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(productoId, ct)
            ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");
        if (!producto.Activo) throw new DomainException($"El producto '{producto.Nombre}' está inactivo y no se puede reservar.");
        if (pesoLb <= 0) throw new DomainException("El peso a reservar debe ser mayor que cero.");
        ReservaReglas.ValidarTelefono(telefono);
        if (fechaRetiroUtc <= DateTime.UtcNow) throw new DomainException("La fecha de retiro debe ser posterior a este momento.");
        ReservaReglas.ValidarHorario(fechaRetiroUtc);

        var disponibilidad = await DisponibilidadAsync(producto, ct);
        if (pesoLb > disponibilidad.DisponibleLb)
            throw new DomainException(
                $"No hay inventario suficiente de '{producto.Nombre}'. Disponible para reservar: {disponibilidad.DisponibleLb:N2} lb.");

        var reserva = new Reserva(producto.Id, producto.Nombre, cliente, telefono!.Trim(), pesoLb, fechaRetiroUtc, usuarioId, usuarioNombre);
        await _reservas.AgregarAsync(reserva, ct);
        await _uow.GuardarCambiosAsync(ct);
        return ReservaDto.Desde(reserva);
    }

    /// <summary>Cancela una reserva activa indicando el motivo; el peso vuelve a estar disponible y el registro se conserva (HU-22).</summary>
    public async Task<ReservaDto> CancelarAsync(int id, string motivo, CancellationToken ct = default)
    {
        var reserva = await _reservas.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");

        reserva.Cancelar(motivo, DateTime.UtcNow);
        _reservas.Actualizar(reserva);
        await _uow.GuardarCambiosAsync(ct);
        return ReservaDto.Desde(reserva);
    }

    public async Task<ReservaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var reserva = await _reservas.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");
        return ReservaDto.Desde(reserva);
    }

    public async Task<IReadOnlyList<ReservaDto>> ListarAsync(EstadoReserva? estado = null, CancellationToken ct = default)
        => (await _reservas.ListarAsync(estado, ct)).Select(ReservaDto.Desde).ToList();

    /// <summary>Existencia, reservado y disponible de un producto (RF-02).</summary>
    public async Task<DisponibilidadDto> DisponibilidadAsync(int productoId, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(productoId, ct)
            ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");
        return await DisponibilidadAsync(producto, ct);
    }

    private async Task<DisponibilidadDto> DisponibilidadAsync(Producto producto, CancellationToken ct)
    {
        var existencias = await _lotes.ListarExistenciasAsync(ct);
        var existencia = existencias.Where(e => e.ProductoId == producto.Id).Sum(e => e.PesoDisponibleLb);
        var reservado = await _reservas.SumaReservadaAsync(producto.Id, ct);
        return new DisponibilidadDto(producto.Id, producto.Nombre, existencia, reservado);
    }
}
