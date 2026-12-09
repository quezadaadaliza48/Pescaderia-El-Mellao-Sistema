using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Reservas;

public sealed record ReservaDto(int Id, string Numero, int ProductoId, string Producto, string Cliente, string? Telefono,
    decimal PesoLb, DateTime FechaRetiroUtc, EstadoReserva Estado, string? MotivoCancelacion, DateTime? CanceladaUtc,
    string CreadaPor, DateTime CreadaUtc)
{
    public DateTime FechaRetiroLocal => DateTime.SpecifyKind(FechaRetiroUtc, DateTimeKind.Utc).ToLocalTime();

    public DateTime? CanceladaLocal => CanceladaUtc is null ? null : DateTime.SpecifyKind(CanceladaUtc.Value, DateTimeKind.Utc).ToLocalTime();

    public bool EstaActiva => Estado == EstadoReserva.Activa;

    public bool EstaCompletada => Estado == EstadoReserva.Completada;

    public static ReservaDto Desde(Reserva r) => new(
        r.Id, r.Numero, r.ProductoId, r.ProductoNombre, r.ClienteNombre, r.ClienteTelefono, r.PesoLb,
        r.FechaRetiroUtc, r.Estado, r.MotivoCancelacion, r.CanceladaUtc, r.CreadaPorNombre, r.CreadoUtc);
}

/// <summary>Cuánto hay de un producto: en inventario, ya reservado y todavía disponible para reservar (RF-02).</summary>
public sealed record DisponibilidadDto(int ProductoId, string Producto, decimal ExistenciaLb, decimal ReservadoLb)
{
    public decimal DisponibleLb => Math.Max(0m, ExistenciaLb - ReservadoLb);
}
