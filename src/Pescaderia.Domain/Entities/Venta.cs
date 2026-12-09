using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>
/// Venta por peso atendida por un cajero (HU-02, HU-08, HU-05). Puede ser física (mostrador) o por delivery;
/// solo las de delivery se pueden devolver.
/// </summary>
public class Venta : EntidadBase
{
    private readonly List<VentaDetalle> _detalles = new();

    private Venta() => CajeroNombre = string.Empty;

    /// <summary>Venta física (en el mostrador): no admite devolución.</summary>
    public Venta(int cajeroId, string cajeroNombre, DateTime fechaUtc)
        : this(cajeroId, cajeroNombre, fechaUtc, TipoVenta.Fisica, null)
    {
    }

    public Venta(int cajeroId, string cajeroNombre, DateTime fechaUtc, TipoVenta tipo, string? direccionEntrega)
        : this(cajeroId, cajeroNombre, fechaUtc, tipo, direccionEntrega, null, null)
    {
    }

    /// <summary>Venta con el nombre del cliente (sale en la factura, HU-08) y observaciones del servicio (HU-12).</summary>
    public Venta(int cajeroId, string cajeroNombre, DateTime fechaUtc, TipoVenta tipo, string? direccionEntrega,
        string? clienteNombre, string? observaciones)
    {
        if (cajeroId <= 0) throw new DomainException("La venta debe tener un cajero.");
        if (string.IsNullOrWhiteSpace(cajeroNombre)) throw new DomainException("El nombre del cajero es obligatorio.");
        if (!Enum.IsDefined(tipo)) throw new DomainException("El tipo de venta no es válido.");
        if (tipo == TipoVenta.Delivery && string.IsNullOrWhiteSpace(direccionEntrega))
            throw new DomainException("La venta por delivery necesita la dirección de entrega.");

        CajeroId = cajeroId;
        CajeroNombre = cajeroNombre.Trim();
        FechaUtc = fechaUtc;
        Tipo = tipo;
        DireccionEntrega = tipo == TipoVenta.Delivery ? direccionEntrega!.Trim() : null;
        Estado = EstadoVenta.Completada;
        ClienteNombre = string.IsNullOrWhiteSpace(clienteNombre) ? ClienteGenerico : clienteNombre.Trim();
        if (ClienteNombre.Length > 120) throw new DomainException("El nombre del cliente no puede pasar de 120 caracteres.");
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        if (Observaciones is { Length: > 300 }) throw new DomainException("Las observaciones no pueden pasar de 300 caracteres.");
    }

    /// <summary>Nombre que sale en la factura cuando no se indica cliente.</summary>
    public const string ClienteGenerico = "Consumidor final";

    public int CajeroId { get; private set; }
    public string CajeroNombre { get; private set; }
    public DateTime FechaUtc { get; private set; }
    /// <summary>Cliente que sale en la factura; "Consumidor final" si el cajero no lo escribe.</summary>
    public string ClienteNombre { get; private set; } = ClienteGenerico;
    public string? Observaciones { get; private set; }
    public decimal Total { get; private set; }
    public IReadOnlyList<VentaDetalle> Detalles => _detalles;

    public TipoVenta Tipo { get; private set; } = TipoVenta.Fisica;
    public string? DireccionEntrega { get; private set; }
    public EstadoVenta Estado { get; private set; } = EstadoVenta.Completada;
    public string? MotivoDevolucion { get; private set; }
    public DateTime? DevueltaUtc { get; private set; }

    /// <summary>Solo una venta por delivery que aún no fue devuelta se puede devolver.</summary>
    public bool PuedeDevolverse => Tipo == TipoVenta.Delivery && Estado == EstadoVenta.Completada;

    /// <summary>Número visible del ticket, derivado del Id.</summary>
    public string Numero => FormatearNumero(Id);

    /// <summary>Formato visible del ticket (ej. T-000012); también lo usan los listados.</summary>
    public static string FormatearNumero(int id) => $"T-{id:D6}";

    /// <summary>
    /// Agrega una línea con el precio vigente del producto y recalcula el total (HU-02, RN-01, RN-02).
    /// No admite pesos ni importes negativos o en cero.
    /// </summary>
    public void AgregarLinea(Producto producto, decimal pesoLb)
    {
        if (producto is null) throw new DomainException("El producto es obligatorio.");
        if (Estado == EstadoVenta.Devuelta) throw new DomainException("No se puede modificar una venta devuelta.");
        if (producto.PrecioPorLibra <= 0) throw new DomainException($"El producto '{producto.Nombre}' no tiene un precio vigente.");

        var subtotal = producto.CalcularPrecio(pesoLb); // valida peso > 0
        // Un peso minúsculo puede redondear el subtotal a 0.00: sería una venta sin valor.
        if (subtotal <= 0) throw new DomainException($"El peso de '{producto.Nombre}' es demasiado pequeño: el subtotal debe ser mayor que cero.");

        _detalles.Add(new VentaDetalle(producto.Id, producto.Nombre, pesoLb, producto.PrecioPorLibra, subtotal));
        Total = _detalles.Sum(d => d.Subtotal);
    }

    /// <summary>
    /// Registra la devolución de la venta. Solo aplica a ventas por delivery: una compra física no tiene devolución.
    /// El motivo es obligatorio y el registro se conserva.
    /// </summary>
    public void Devolver(string motivo, DateTime ahoraUtc)
    {
        if (Tipo != TipoVenta.Delivery)
            throw new DomainException("Las compras físicas no tienen devolución: solo se pueden devolver las ventas por delivery.");
        if (Estado == EstadoVenta.Devuelta) throw new DomainException("La venta ya fue devuelta.");
        if (string.IsNullOrWhiteSpace(motivo)) throw new DomainException("El motivo de la devolución es obligatorio.");

        Estado = EstadoVenta.Devuelta;
        MotivoDevolucion = motivo.Trim();
        DevueltaUtc = ahoraUtc;
    }
}
