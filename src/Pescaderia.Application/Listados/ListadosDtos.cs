using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Listados;

/// <summary>Fila del listado de ventas (sin cargar las líneas completas).</summary>
public sealed record VentaResumenDto(int Id, string Numero, DateTime FechaUtc, string Cajero, decimal Total,
    int Lineas, decimal Libras)
{
    public DateTime FechaLocal => DateTime.SpecifyKind(FechaUtc, DateTimeKind.Utc).ToLocalTime();

    public TipoVenta Tipo { get; init; } = TipoVenta.Fisica;
    public EstadoVenta Estado { get; init; } = EstadoVenta.Completada;
    public bool EstaDevuelta => Estado == EstadoVenta.Devuelta;
    public string Cliente { get; init; } = Venta.ClienteGenerico;
    public string TipoTexto => TicketDto.NombreTipo(Tipo);
}

/// <summary>Fila de la bitácora de auditoría.</summary>
public sealed record AuditLogDto(int Id, DateTime FechaUtc, string Usuario, string Accion, string Entidad,
    string? EntidadId, string? Campo, string? ValorAnterior, string? ValorNuevo)
{
    public DateTime FechaLocal => DateTime.SpecifyKind(FechaUtc, DateTimeKind.Utc).ToLocalTime();
}

/// <summary>
/// Página de ventas más los totales de todo el período filtrado (no solo de la página).
/// Los totales no incluyen las ventas devueltas.
/// </summary>
public sealed record VentasPaginadas(Pagina<VentaResumenDto> Pagina, decimal TotalIngresos, decimal TotalLibras);
