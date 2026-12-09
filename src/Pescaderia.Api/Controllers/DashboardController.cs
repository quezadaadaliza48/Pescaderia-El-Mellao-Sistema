using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;

namespace Pescaderia.Api.Controllers;

/// <summary>Datos del tablero de inicio: negocio completo para el administrador, solo sus ventas para el cajero.</summary>
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly VentaService _ventas;
    private readonly ProductoService _productos;
    private readonly EntradaMercanciaService _entradas;
    private readonly CierreCajaService _cierre;

    public DashboardController(VentaService ventas, ProductoService productos, EntradaMercanciaService entradas,
        CierreCajaService cierre)
    {
        _ventas = ventas;
        _productos = productos;
        _entradas = entradas;
        _cierre = cierre;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Obtener(CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        var esAdmin = User.IsInRole(Roles.Administrador);
        var nombre = User.Identity?.Name ?? string.Empty;

        var delDia = await _ventas.VentasDelDiaAsync(hoy, ct);
        IReadOnlyList<TicketDto> visibles = esAdmin
            ? delDia
            : delDia.Where(v => string.Equals(v.Cajero, nombre, StringComparison.OrdinalIgnoreCase)).ToList();

        var ultimas = visibles.OrderByDescending(v => v.FechaUtc).Take(5).ToList();
        var ingresos = visibles.Sum(v => v.Total);
        var libras = visibles.SelectMany(v => v.Lineas).Sum(l => l.PesoLb);

        if (!esAdmin)
            return Ok(new DashboardDto(false, visibles.Count, ingresos, libras, ultimas, null, null, null, null));

        var productos = await _productos.ListarAsync(ct);
        var existencias = await _entradas.ExistenciasAsync(ct);
        var sinExistencia = productos.Count(p => !existencias.Any(e => e.ProductoId == p.Id && e.PesoDisponibleLb > 0));
        var top = (await _cierre.GenerarAsync(hoy, ct)).PorProducto.Take(5).ToList();

        return Ok(new DashboardDto(true, visibles.Count, ingresos, libras, ultimas, productos.Count,
            existencias.Sum(e => e.PesoDisponibleLb), sinExistencia, top));
    }
}
