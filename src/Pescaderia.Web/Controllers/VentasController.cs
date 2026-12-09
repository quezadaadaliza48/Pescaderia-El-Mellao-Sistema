using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;
using Pescaderia.Web.Servicios;

namespace Pescaderia.Web.Controllers;

/// <summary>Ventas por peso (HU-02), ticket (HU-08) y devolución de las ventas por delivery.</summary>
[Authorize(Policy = Permisos.VentasVer)]
public class VentasController : Controller
{
    private readonly VentaService _ventas;
    private readonly ProductoService _productos;
    private readonly ListadosService _listados;
    private readonly InventarioService _inventario;
    private readonly ReporteVentasService _reportes;

    public VentasController(VentaService ventas, ProductoService productos, ListadosService listados, InventarioService inventario,
        ReporteVentasService reportes)
    {
        _inventario = inventario;
        _reportes = reportes;
        _ventas = ventas;
        _productos = productos;
        _listados = listados;
    }

    /// <summary>
    /// Historial de ventas dividido en diario, semanal (lunes a domingo) o mensual, con gráficos, búsqueda y paginación.
    /// Por defecto muestra el día de hoy. <c>fecha</c> es cualquier día del período que se quiere ver.
    /// </summary>
    public async Task<IActionResult> Index(string? periodo, string? fecha, string? texto, int? pagina)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        var referencia = DateOnly.TryParse(fecha, out var f) ? f : hoy;
        var tipo = Enum.TryParse<PeriodoReporte>(periodo, true, out var pr) && Enum.IsDefined(pr) ? pr : PeriodoReporte.Diario;
        var (inicio, fin) = ReporteVentasService.Rango(tipo, referencia);

        var resultado = await _listados.VentasAsync(inicio, fin, texto, pagina);
        var reporte = await _reportes.GenerarAsync(tipo, referencia);

        var (anterior, siguiente) = tipo switch
        {
            PeriodoReporte.Semanal => (referencia.AddDays(-7), referencia.AddDays(7)),
            PeriodoReporte.Mensual => (referencia.AddMonths(-1), referencia.AddMonths(1)),
            _ => (referencia.AddDays(-1), referencia.AddDays(1))
        };

        var etiqueta = tipo switch
        {
            PeriodoReporte.Semanal => $"Semana del {inicio:dd/MM/yyyy} al {fin:dd/MM/yyyy}",
            PeriodoReporte.Mensual => FormatoFechas.Mes(inicio),
            _ => referencia == hoy ? $"Hoy, {referencia:dd/MM/yyyy}" : FormatoFechas.DiaLargo(referencia)
        };

        return View(new VentasListadoViewModel
        {
            Pagina = resultado.Pagina,
            Texto = texto,
            Desde = inicio,
            Hasta = fin,
            TotalIngresos = resultado.TotalIngresos,
            TotalLibras = resultado.TotalLibras,
            Periodo = tipo,
            Fecha = referencia,
            Anterior = anterior,
            Siguiente = siguiente,
            Etiqueta = etiqueta,
            Reporte = reporte
        });
    }

    [HttpGet]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<IActionResult> Nueva() => View(await CargarProductos(new VentaFormViewModel()));

    /// <summary>Cálculo inmediato del total mientras el cajero escribe el peso (HU-02, RNF-01).</summary>
    [HttpGet]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<IActionResult> Calcular(int productoId, decimal pesoLb)
    {
        try
        {
            var total = await _productos.CalcularPrecioAsync(productoId, pesoLb);
            return Json(new { ok = true, total });
        }
        catch (DomainException ex) { return Json(new { ok = false, mensaje = ex.Message }); }
        catch (KeyNotFoundException) { return Json(new { ok = false, mensaje = "Producto no encontrado." }); }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<IActionResult> Nueva(VentaFormViewModel model)
    {
        // La factura no se puede terminar sin el nombre del cliente.
        if (string.IsNullOrWhiteSpace(model.Cliente))
        {
            ModelState.Remove(nameof(model.Cliente));
            ModelState.AddModelError(nameof(model.Cliente), "Escriba el nombre del cliente: sin él no se puede terminar la factura.");
            return View(await CargarProductos(model));
        }

        // Las filas vacías se ignoran; las incompletas se reportan.
        var lineas = new List<LineaVentaSolicitud>();
        foreach (var l in model.Lineas ?? new List<LineaVentaViewModel>())
        {
            if (l.ProductoId is null && l.PesoLb is null) continue;
            if (l.ProductoId is null || l.PesoLb is null)
            {
                ModelState.AddModelError(string.Empty, "Cada línea necesita producto y peso.");
                return View(await CargarProductos(model));
            }
            lineas.Add(new LineaVentaSolicitud(l.ProductoId.Value, l.PesoLb.Value));
        }

        try
        {
            var cajeroId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cajero = User.Identity?.Name ?? "Cajero";
            var ticket = await _ventas.RegistrarAsync(cajeroId, cajero, lineas, model.Tipo, model.DireccionEntrega,
                model.Cliente, model.Observaciones);
            return RedirectToAction(nameof(Ticket), new { id = ticket.Id });
        }
        catch (Exception ex) when (ex is DomainException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await CargarProductos(model));
        }
    }

    /// <summary>
    /// Devolución de una venta. Solo las ventas por delivery se pueden devolver: una compra física no tiene devolución
    /// (el botón ni aparece y, si se fuerza la petición, el dominio la rechaza).
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permisos.VentasDevolver)]
    public async Task<IActionResult> Devolver(int id, string? motivo)
    {
        try
        {
            var ticket = await _ventas.DevolverAsync(id, motivo ?? string.Empty);
            TempData["Ok"] = $"La venta {ticket.Numero} fue devuelta y {ticket.Lineas.Sum(l => l.PesoLb):N2} lb regresaron al inventario.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Ticket), new { id });
    }

    public async Task<IActionResult> Ticket(int id)
    {
        var ticket = await _ventas.ObtenerTicketAsync(id);
        return ticket is null ? NotFound() : View(ticket);
    }

    private async Task<VentaFormViewModel> CargarProductos(VentaFormViewModel model)
    {
        model.Productos = await _productos.ListarActivosAsync();
        // Lo reservado para otros clientes no sale como disponible para vender: se muestra lo libre (existencia − reservado).
        model.Existencias = (await _inventario.ConsultarAsync())
            .ToDictionary(i => i.ProductoId, i => i.DisponibleLb);
        if (model.Lineas.Count == 0) model.Lineas.Add(new LineaVentaViewModel());
        return model;
    }
}
