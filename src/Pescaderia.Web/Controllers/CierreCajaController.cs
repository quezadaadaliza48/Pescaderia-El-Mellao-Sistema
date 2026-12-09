using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Web.Controllers;

/// <summary>Resumen diario de ingresos y cierre de caja (HU-05).</summary>
[Authorize(Policy = Permisos.CajaVer)]
public class CierreCajaController : Controller
{
    private readonly CierreCajaService _cierre;
    public CierreCajaController(CierreCajaService cierre) => _cierre = cierre;

    public async Task<IActionResult> Index(string? fecha)
    {
        var dia = DateOnly.TryParse(fecha, out var f) ? f : DateOnly.FromDateTime(DateTime.Now);
        return View(await _cierre.GenerarAsync(dia));
    }
}
