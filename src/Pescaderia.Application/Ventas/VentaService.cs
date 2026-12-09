using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Ventas;

/// <summary>
/// Registro de ventas por peso, emisión del ticket (HU-02, HU-08), salida de inventario por FIFO (HU-19)
/// y devolución de ventas por delivery.
/// Nunca acepta pesos, subtotales ni totales negativos o en cero, y nunca vende más de lo que hay en inventario:
/// el stock no puede quedar en negativo.
/// </summary>
public class VentaService
{
    private readonly IProductoRepositorio _productos;
    private readonly IVentaRepositorio _ventas;
    private readonly ILoteRepositorio _lotes;
    private readonly IUnitOfWork _uow;
    private readonly IReservaRepositorio? _reservas;

    /// <summary>Sin reservas: solo para pruebas que no usan reservas. La aplicación usa el constructor completo.</summary>
    public VentaService(IProductoRepositorio productos, IVentaRepositorio ventas, ILoteRepositorio lotes, IUnitOfWork uow)
        : this(productos, ventas, lotes, uow, null)
    {
    }

    public VentaService(IProductoRepositorio productos, IVentaRepositorio ventas, ILoteRepositorio lotes, IUnitOfWork uow,
        IReservaRepositorio? reservas)
    {
        _productos = productos;
        _ventas = ventas;
        _lotes = lotes;
        _uow = uow;
        _reservas = reservas;
    }

    // Las dos primeras sobrecargas no piden cliente y solo existen para pruebas y usos internos: la factura queda a
    // nombre de "Consumidor final". La web y la API usan la sobrecarga con cliente, que lo exige.

    /// <summary>Registra una venta física (en el mostrador) con los precios vigentes y devuelve el ticket (HU-08).</summary>
    public Task<TicketDto> RegistrarAsync(int cajeroId, string cajeroNombre,
        IReadOnlyList<LineaVentaSolicitud> lineas, CancellationToken ct = default)
        => RegistrarAsync(cajeroId, cajeroNombre, lineas, TipoVenta.Fisica, null, ct);

    /// <summary>Registra la venta (física o por delivery, con su dirección de entrega) y devuelve el ticket (HU-08).</summary>
    public Task<TicketDto> RegistrarAsync(int cajeroId, string cajeroNombre,
        IReadOnlyList<LineaVentaSolicitud> lineas, TipoVenta tipo, string? direccionEntrega, CancellationToken ct = default)
        => RegistrarAsync(cajeroId, cajeroNombre, lineas, tipo, direccionEntrega, Venta.ClienteGenerico, null, ct);

    /// <summary>
    /// Registra la venta con el nombre del cliente (sale en la factura) y observaciones. El nombre del cliente es
    /// obligatorio: no se puede terminar la factura sin él. Descuenta el peso de los lotes más antiguos primero (FIFO)
    /// y rechaza la venta completa si algún producto no tiene inventario suficiente. Lo que está reservado para otros
    /// clientes no se puede vender: solo se vende lo que queda libre (existencia − reservado).
    /// </summary>
    public Task<TicketDto> RegistrarAsync(int cajeroId, string cajeroNombre,
        IReadOnlyList<LineaVentaSolicitud> lineas, TipoVenta tipo, string? direccionEntrega,
        string? clienteNombre, string? observaciones, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(clienteNombre))
            throw new DomainException("El nombre del cliente es obligatorio para terminar la factura.");

        return RegistrarInternoAsync(cajeroId, cajeroNombre, lineas, tipo, direccionEntrega, clienteNombre, observaciones, null, ct);
    }

    /// <summary>
    /// Completa una reserva activa: el cliente retira su producto, se registra la venta a su nombre (ticket), el peso
    /// sale de los lotes más antiguos (FIFO) y la reserva pasa a "Completada" (su peso deja de estar reservado).
    /// </summary>
    public async Task<TicketDto> CompletarReservaAsync(int reservaId, int cajeroId, string cajeroNombre, CancellationToken ct = default)
    {
        if (_reservas is null) throw new InvalidOperationException("Las reservas no están disponibles en este servicio.");

        var reserva = await _reservas.ObtenerAsync(reservaId, ct)
            ?? throw new KeyNotFoundException($"Reserva {reservaId} no encontrada.");
        if (!reserva.EstaActiva)
            throw new DomainException(reserva.Estado == EstadoReserva.Cancelada
                ? "No se puede completar una reserva cancelada."
                : "La reserva ya fue completada.");

        var lineas = new[] { new LineaVentaSolicitud(reserva.ProductoId, reserva.PesoLb) };
        return await RegistrarInternoAsync(cajeroId, cajeroNombre, lineas, TipoVenta.Fisica, null,
            reserva.ClienteNombre, $"Retiro de la reserva {reserva.Numero}", reserva, ct);
    }

    private async Task<TicketDto> RegistrarInternoAsync(int cajeroId, string cajeroNombre,
        IReadOnlyList<LineaVentaSolicitud> lineas, TipoVenta tipo, string? direccionEntrega,
        string? clienteNombre, string? observaciones, Reserva? reservaACompletar, CancellationToken ct)
    {
        if (lineas is null || lineas.Count == 0)
            throw new DomainException("La venta debe incluir al menos un producto.");

        var venta = new Venta(cajeroId, cajeroNombre, DateTime.UtcNow, tipo, direccionEntrega, clienteNombre, observaciones);
        var pedidos = new List<(Producto Producto, decimal PesoLb)>();

        foreach (var linea in lineas)
        {
            var peso = Math.Round(linea.PesoLb, 3, MidpointRounding.AwayFromZero);
            if (peso <= 0) throw new DomainException("El peso de cada producto debe ser mayor que cero: no se permiten ventas negativas.");

            var producto = await _productos.ObtenerAsync(linea.ProductoId, ct)
                ?? throw new KeyNotFoundException($"Producto {linea.ProductoId} no encontrado.");
            if (!producto.Activo) throw new DomainException($"El producto '{producto.Nombre}' está inactivo y no se puede vender.");

            venta.AgregarLinea(producto, peso);
            pedidos.Add((producto, peso));
        }

        if (venta.Total <= 0) throw new DomainException("El total de la venta debe ser mayor que cero.");

        // Lo reservado para otros clientes no está disponible para vender (la reserva que se completa sí se descuenta de ella misma).
        IReadOnlyDictionary<int, decimal> reservado = new Dictionary<int, decimal>();
        if (_reservas is not null) reservado = await _reservas.SumasReservadasAsync(ct);

        // Primera pasada: verificar el inventario de cada producto SIN modificar nada (todo o nada).
        var lotesPorProducto = new Dictionary<int, List<Lote>>();
        foreach (var grupo in pedidos.GroupBy(p => p.Producto.Id))
        {
            var lotes = (await _lotes.ListarDisponiblesFifoAsync(grupo.Key, ct))
                .Where(l => l.PesoDisponibleLb > 0)
                .OrderBy(l => l.FechaEntradaUtc).ThenBy(l => l.Id)
                .ToList();
            lotesPorProducto[grupo.Key] = lotes;

            var pedido = grupo.Sum(g => g.PesoLb);
            var disponible = lotes.Sum(l => l.PesoDisponibleLb);
            var reservadoLb = reservado.TryGetValue(grupo.Key, out var r) ? r : 0m;
            if (reservaACompletar is not null && reservaACompletar.ProductoId == grupo.Key)
                reservadoLb = Math.Max(0m, reservadoLb - reservaACompletar.PesoLb);
            var libre = Math.Max(0m, disponible - reservadoLb);

            if (pedido > libre)
            {
                var nombre = grupo.First().Producto.Nombre;
                if (reservadoLb > 0m)
                    throw new DomainException(
                        $"No hay inventario suficiente de '{nombre}' para vender: hay {disponible:N2} lb en existencia, pero {reservadoLb:N2} lb están reservadas. Disponible para vender: {libre:N2} lb, solicitado {pedido:N2} lb.");
                throw new DomainException(
                    $"No hay inventario suficiente de '{nombre}': disponible {disponible:N2} lb, solicitado {pedido:N2} lb. No se permiten ventas con stock negativo.");
            }
        }

        // Segunda pasada: sacar el peso de los lotes más antiguos primero (FIFO / PEPS).
        var salidas = new List<SalidaLote>();
        foreach (var (producto, peso) in pedidos)
        {
            var pendiente = peso;
            foreach (var lote in lotesPorProducto[producto.Id])
            {
                if (pendiente <= 0) break;
                var tomar = Math.Min(lote.PesoDisponibleLb, pendiente);
                if (tomar <= 0) continue;

                lote.Descontar(tomar);
                _lotes.Actualizar(lote);
                salidas.Add(new SalidaLote(venta, lote, tomar));
                pendiente -= tomar;
            }
        }

        // Una sola confirmación: la venta, sus salidas, el nuevo saldo de los lotes y (si aplica) la reserva completada se guardan juntos.
        if (reservaACompletar is not null)
        {
            reservaACompletar.Completar(DateTime.UtcNow);
            _reservas!.Actualizar(reservaACompletar);
        }

        await _ventas.AgregarAsync(venta, ct);
        foreach (var salida in salidas) await _lotes.AgregarSalidaAsync(salida, ct);
        await _uow.GuardarCambiosAsync(ct);

        return ConLotes(TicketDto.Desde(venta), salidas);
    }

    /// <summary>
    /// Devuelve una venta por delivery indicando el motivo y regresa el peso a los lotes de los que salió.
    /// Una compra física no tiene devolución: el dominio lo rechaza con un <see cref="DomainException"/>.
    /// </summary>
    public async Task<TicketDto> DevolverAsync(int ventaId, string motivo, CancellationToken ct = default)
    {
        var venta = await _ventas.ObtenerParaActualizarAsync(ventaId, ct)
            ?? throw new KeyNotFoundException($"Venta {ventaId} no encontrada.");

        venta.Devolver(motivo, DateTime.UtcNow); // valida: solo delivery, una sola vez, con motivo

        var salidas = await _lotes.ListarSalidasDeVentaAsync(ventaId, ct);
        foreach (var salida in salidas.Where(s => s.Lote is not null))
        {
            salida.Lote!.Reponer(salida.PesoLb);
            _lotes.Actualizar(salida.Lote);
        }

        _ventas.Actualizar(venta);
        await _uow.GuardarCambiosAsync(ct);
        return ConLotes(TicketDto.Desde(venta), salidas);
    }

    /// <summary>
    /// Ventas por delivery entre dos días (hora local del servidor), las más recientes primero: base de la pantalla de
    /// devoluciones. Incluye las ya devueltas para conservar el historial.
    /// </summary>
    public async Task<IReadOnlyList<TicketDto>> ListarDeliveryAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default)
    {
        if (hasta < desde) (desde, hasta) = (hasta, desde);
        var (desdeUtc, _) = RangoUtc(desde);
        var (_, hastaUtc) = RangoUtc(hasta);
        return (await _ventas.ListarEntreAsync(desdeUtc, hastaUtc, ct))
            .Where(v => v.Tipo == TipoVenta.Delivery)
            .OrderByDescending(v => v.FechaUtc)
            .Select(TicketDto.Desde)
            .ToList();
    }

    public async Task<TicketDto?> ObtenerTicketAsync(int id, CancellationToken ct = default)
    {
        var venta = await _ventas.ObtenerAsync(id, ct);
        if (venta is null) return null;
        var salidas = await _lotes.ListarSalidasDeVentaAsync(id, ct);
        return ConLotes(TicketDto.Desde(venta), salidas);
    }

    /// <summary>Ventas efectivas del día: las devueltas no cuentan como ingreso.</summary>
    public async Task<IReadOnlyList<TicketDto>> VentasDelDiaAsync(DateOnly fecha, CancellationToken ct = default)
    {
        var (desde, hasta) = RangoUtc(fecha);
        return (await _ventas.ListarEntreAsync(desde, hasta, ct))
            .Where(v => v.Estado == EstadoVenta.Completada)
            .Select(TicketDto.Desde).ToList();
    }

    /// <summary>Convierte un día calendario (hora local del servidor) a un rango UTC [desde, hasta).</summary>
    public static (DateTime DesdeUtc, DateTime HastaUtc) RangoUtc(DateOnly fecha)
    {
        var inicio = fecha.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return (TimeZoneInfo.ConvertTimeToUtc(inicio, TimeZoneInfo.Local),
                TimeZoneInfo.ConvertTimeToUtc(inicio.AddDays(1), TimeZoneInfo.Local));
    }

    private static TicketDto ConLotes(TicketDto ticket, IEnumerable<SalidaLote> salidas)
        => ticket with
        {
            Lotes = salidas.Select(s => s.LoteCodigo).Distinct().OrderBy(c => c).ToList()
        };
}
