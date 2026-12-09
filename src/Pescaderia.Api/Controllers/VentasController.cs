using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;

namespace Pescaderia.Api.Controllers;

/// <summary>Ventas por peso con cálculo automático (HU-02), ticket (HU-08) y devolución de ventas por delivery.</summary>
[ApiController]
[Route("api/ventas")]
public class VentasController : ControllerBase
{
    private readonly VentaService _ventas;
    private readonly ProductoService _productos;
    private readonly ListadosService _listados;

    public VentasController(VentaService ventas, ProductoService productos, ListadosService listados)
    {
        _ventas = ventas;
        _productos = productos;
        _listados = listados;
    }

    /// <summary>
    /// Historial de ventas por período (por defecto, hoy; fechas en formato yyyy-MM-dd) con búsqueda por cajero o
    /// ticket y paginación. Incluye los totales de todo el período, no solo de la página.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = Permisos.VentasVer)]
    public async Task<ActionResult<VentasPaginadas>> Listar(DateOnly? desde, DateOnly? hasta, string? texto,
        int? pagina, int? tamano, CancellationToken ct)
    {
        var inicio = desde ?? DateOnly.FromDateTime(DateTime.Now);
        var fin = hasta ?? inicio;
        return Ok(await _listados.VentasAsync(inicio, fin, texto, pagina, tamano, ct));
    }

    /// <summary>Ventas por delivery del período (por defecto, los últimos 30 días), con las ya devueltas: base de las devoluciones.</summary>
    [HttpGet("delivery")]
    [Authorize(Policy = Permisos.VentasDevolver)]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> ListarDelivery(DateOnly? desde, DateOnly? hasta, CancellationToken ct)
    {
        var fin = hasta ?? DateOnly.FromDateTime(DateTime.Now);
        var inicio = desde ?? fin.AddDays(-30);
        return Ok(await _ventas.ListarDeliveryAsync(inicio, fin, ct));
    }

    /// <summary>Ticket con el peso, el precio por libra y el total de cada línea (HU-08).</summary>
    [HttpGet("{id:int}")]
    [Authorize(Policy = Permisos.VentasVer)]
    public async Task<ActionResult<TicketDto>> ObtenerTicket(int id, CancellationToken ct)
    {
        var ticket = await _ventas.ObtenerTicketAsync(id, ct);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    /// <summary>Total inmediato mientras el cajero escribe el peso (HU-02, RNF-01).</summary>
    [HttpGet("calcular")]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<ActionResult<CalculoPrecioDto>> Calcular(int productoId, decimal pesoLb, CancellationToken ct)
    {
        var total = await _productos.CalcularPrecioAsync(productoId, pesoLb, ct);
        return Ok(new CalculoPrecioDto(productoId, pesoLb, total));
    }

    /// <summary>
    /// Registra la venta con los precios vigentes. El cajero es el usuario del token. Tipo = Fisica (por defecto) o Delivery
    /// (con DireccionEntrega). Cliente sale en la factura. Pesos y totales negativos o en cero, y cantidades mayores que
    /// el inventario (stock negativo), se rechazan con 400; el peso sale de los lotes más antiguos primero (FIFO).
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<ActionResult<TicketDto>> Registrar(VentaSolicitud solicitud, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var cajeroId)) return Unauthorized();

        var cajero = User.Identity?.Name ?? "Cajero";
        var lineas = solicitud.Lineas.Select(l => new LineaVentaSolicitud(l.ProductoId, l.PesoLb)).ToList();
        var ticket = await _ventas.RegistrarAsync(cajeroId, cajero, lineas, solicitud.Tipo, solicitud.DireccionEntrega,
            solicitud.Cliente, solicitud.Observaciones, ct);
        return CreatedAtAction(nameof(ObtenerTicket), new { id = ticket.Id }, ticket);
    }

    /// <summary>
    /// Devuelve una venta por delivery indicando la descripción (motivo) y regresa el peso al inventario, al lote del que salió.
    /// Una compra física no tiene devolución (400).
    /// </summary>
    [HttpPost("{id:int}/devolucion")]
    [Authorize(Policy = Permisos.VentasDevolver)]
    public async Task<ActionResult<TicketDto>> Devolver(int id, DevolucionSolicitud solicitud, CancellationToken ct)
        => Ok(await _ventas.DevolverAsync(id, solicitud.Motivo, ct));
}
