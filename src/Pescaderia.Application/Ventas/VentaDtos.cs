using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Ventas;

public sealed record LineaVentaSolicitud(int ProductoId, decimal PesoLb);

public sealed record TicketLineaDto(string Producto, decimal PesoLb, decimal PrecioPorLibra, decimal Subtotal);

public sealed record TicketDto(int Id, string Numero, DateTime FechaUtc, string Cajero, decimal Total,
    IReadOnlyList<TicketLineaDto> Lineas)
{
    public DateTime FechaLocal => DateTime.SpecifyKind(FechaUtc, DateTimeKind.Utc).ToLocalTime();

    /// <summary>Física (mostrador) o Delivery. Solo el delivery admite devolución.</summary>
    public TipoVenta Tipo { get; init; } = TipoVenta.Fisica;

    /// <summary>Dirección de entrega (solo en ventas por delivery).</summary>
    public string? DireccionEntrega { get; init; }

    public EstadoVenta Estado { get; init; } = EstadoVenta.Completada;
    public string? MotivoDevolucion { get; init; }
    public DateTime? DevueltaUtc { get; init; }

    /// <summary>Cliente que sale en la factura ("Consumidor final" si no se indicó).</summary>
    public string Cliente { get; init; } = Venta.ClienteGenerico;

    /// <summary>Observaciones del servicio al cliente (HU-12).</summary>
    public string? Observaciones { get; init; }

    /// <summary>Lotes de los que salió el producto (FIFO, HU-19), para la trazabilidad.</summary>
    public IReadOnlyList<string> Lotes { get; init; } = Array.Empty<string>();

    public bool EsDelivery => Tipo == TipoVenta.Delivery;
    public bool EstaDevuelta => Estado == EstadoVenta.Devuelta;

    /// <summary>La compra física no tiene devolución; el delivery sí, una sola vez.</summary>
    public bool PuedeDevolverse => EsDelivery && !EstaDevuelta;

    public DateTime? DevueltaLocal => DevueltaUtc is null ? null : DateTime.SpecifyKind(DevueltaUtc.Value, DateTimeKind.Utc).ToLocalTime();

    public static string NombreTipo(TipoVenta tipo) => tipo == TipoVenta.Delivery ? "Delivery" : "Compra física";

    public string TipoTexto => NombreTipo(Tipo);

    public static TicketDto Desde(Venta v) => new(
        v.Id, v.Numero, v.FechaUtc, v.CajeroNombre, v.Total,
        v.Detalles.Select(d => new TicketLineaDto(d.ProductoNombre, d.PesoLb, d.PrecioPorLibra, d.Subtotal)).ToList())
    {
        Tipo = v.Tipo,
        DireccionEntrega = v.DireccionEntrega,
        Estado = v.Estado,
        MotivoDevolucion = v.MotivoDevolucion,
        DevueltaUtc = v.DevueltaUtc,
        Cliente = v.ClienteNombre,
        Observaciones = v.Observaciones
    };
}
