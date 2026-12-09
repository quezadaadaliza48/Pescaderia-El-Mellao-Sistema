using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>
/// Apartado de devoluciones. Solo las ventas por delivery se pueden devolver (una compra física no tiene devolución).
/// Cada devolución pide la descripción y regresa automáticamente al inventario el peso que había salido, al mismo lote.
/// </summary>
[Authorize(Policy = Permisos.VentasDevolver)]
public class DevolucionesController : Controller
{
    private const int DiasPorDefecto = 30;

    private readonly VentaService _ventas;

    public DevolucionesController(VentaService ventas) => _ventas = ventas;

    public async Task<IActionResult> Index(string? desde, string? hasta)
    {
        var fin = DateOnly.TryParse(hasta, out var h) ? h : DateOnly.FromDateTime(DateTime.Now);
        var inicio = DateOnly.TryParse(desde, out var d) ? d : fin.AddDays(-DiasPorDefecto);
        if (fin < inicio) (inicio, fin) = (fin, inicio);

        var deliveries = await _ventas.ListarDeliveryAsync(inicio, fin);
        return View(new DevolucionesViewModel
        {
            Desde = inicio,
            Hasta = fin,
            PorDevolver = deliveries.Where(t => t.PuedeDevolverse).ToList(),
            Devueltas = deliveries.Where(t => t.EstaDevuelta).ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Devolver(int id, string? descripcion, string? desde, string? hasta)
    {
        try
        {
            var ticket = await _ventas.DevolverAsync(id, descripcion ?? string.Empty);
            TempData["Ok"] = $"La venta {ticket.Numero} fue devuelta y {ticket.Lineas.Sum(l => l.PesoLb):N2} lb regresaron al inventario.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { desde, hasta });
    }
}
