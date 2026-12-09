using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

public class HomeController : Controller
{
    private readonly VentaService _ventas;
    private readonly ProductoService _productos;
    private readonly EntradaMercanciaService _entradas;
    private readonly CierreCajaService _cierre;
    private readonly InventarioService _inventario;
    private readonly IAuthorizationService _autorizacion;

    public HomeController(VentaService ventas, ProductoService productos, EntradaMercanciaService entradas, CierreCajaService cierre,
        InventarioService inventario, IAuthorizationService autorizacion)
    {
        _inventario = inventario;
        _autorizacion = autorizacion;
        _ventas = ventas;
        _productos = productos;
        _entradas = entradas;
        _cierre = cierre;
    }

    /// <summary>Tablero de inicio: el administrador ve el negocio completo; el cajero, sus ventas del día.</summary>
    public async Task<IActionResult> Index()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        var esAdmin = User.IsInRole(Roles.Administrador);
        var nombre = User.Identity?.Name ?? string.Empty;

        var delDia = await _ventas.VentasDelDiaAsync(hoy);
        IReadOnlyList<TicketDto> visibles = esAdmin
            ? delDia
            : delDia.Where(v => string.Equals(v.Cajero, nombre, StringComparison.OrdinalIgnoreCase)).ToList();

        var modelo = new DashboardViewModel
        {
            EsAdministrador = esAdmin,
            Saludo = nombre,
            VentasHoy = visibles.Count,
            IngresosHoy = visibles.Sum(v => v.Total),
            LibrasHoy = visibles.SelectMany(v => v.Lineas).Sum(l => l.PesoLb),
            UltimasVentas = visibles.OrderByDescending(v => v.FechaUtc).Take(5).ToList()
        };

        // Alertas de stock bajo o agotado (HU-11) para quien puede ver el inventario (administrador y cajero).
        if ((await _autorizacion.AuthorizeAsync(User, null, Permisos.InventarioVer)).Succeeded)
        {
            modelo.PuedeVerInventario = true;
            modelo.Alertas = await _inventario.AlertasAsync();
        }

        if (esAdmin)
        {
            var productos = await _productos.ListarAsync();
            var existencias = await _entradas.ExistenciasAsync();

            modelo.ProductosRegistrados = productos.Count;
            modelo.LibrasEnInventario = existencias.Sum(e => e.PesoDisponibleLb);
            modelo.ProductosSinExistencia = productos.Count(p =>
                !existencias.Any(e => e.ProductoId == p.Id && e.PesoDisponibleLb > 0));
            modelo.TopProductos = (await _cierre.GenerarAsync(hoy)).PorProducto.Take(5).ToList();
        }

        return View(modelo);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
