using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Resumen diario de ingresos y cierre de caja (HU-05).</summary>
[ApiController]
[Route("api/cierre-caja")]
[Authorize(Policy = Permisos.CajaVer)]
public class CierreCajaController : ControllerBase
{
    private readonly CierreCajaService _cierre;

    public CierreCajaController(CierreCajaService cierre) => _cierre = cierre;

    /// <summary>Cierre del día indicado (yyyy-MM-dd); por defecto, hoy.</summary>
    [HttpGet]
    public async Task<ActionResult<CierreCajaDto>> Obtener(DateOnly? fecha, CancellationToken ct)
        => Ok(await _cierre.GenerarAsync(fecha ?? DateOnly.FromDateTime(DateTime.Now), ct));
}
