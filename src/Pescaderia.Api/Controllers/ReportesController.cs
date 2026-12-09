using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Reportes consolidados. Usan el permiso Caja.Ver ("Ver el cierre de caja y sus reportes").</summary>
[ApiController]
[Route("api/reportes")]
[Authorize(Policy = Permisos.CajaVer)]
public class ReportesController : ControllerBase
{
    private readonly ReporteVentasService _reporte;

    public ReportesController(ReporteVentasService reporte) => _reporte = reporte;

    /// <summary>
    /// Ventas del período que contiene la fecha (HU-13): Diario, Semanal (lunes a domingo) o Mensual.
    /// Devuelve ingresos, libras, detalle por día (con ceros) y por producto.
    /// </summary>
    [HttpGet("ventas")]
    public async Task<ActionResult<ReporteVentasDto>> Ventas(PeriodoReporte periodo = PeriodoReporte.Diario,
        DateOnly? fecha = null, CancellationToken ct = default)
        => Ok(await _reporte.GenerarAsync(periodo, fecha ?? DateOnly.FromDateTime(DateTime.Now), ct));
}
