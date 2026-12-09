using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Entrada de mercancía por peso; cada entrada crea un lote (HU-01, RN-01).</summary>
[ApiController]
[Route("api/entradas")]
public class EntradasController : ControllerBase
{
    private readonly EntradaMercanciaService _entradas;
    private readonly ListadosService _listados;

    public EntradasController(EntradaMercanciaService entradas, ListadosService listados)
    {
        _entradas = entradas;
        _listados = listados;
    }

    [HttpGet]
    [Authorize(Policy = Permisos.EntradasVer)]
    public async Task<ActionResult<Pagina<EntradaDto>>> Listar(string? texto, int? pagina, int? tamano, CancellationToken ct)
        => Ok(await _listados.EntradasAsync(texto, pagina, tamano, ct));

    /// <summary>Registra el peso (lb) que ingresa de un suplidor, crea el lote y actualiza el inventario.</summary>
    [HttpPost]
    [Authorize(Policy = Permisos.EntradasCrear)]
    public async Task<ActionResult<EntradaDto>> Registrar(EntradaSolicitud solicitud, CancellationToken ct)
    {
        var entrada = await _entradas.RegistrarAsync(solicitud.ProductoId, solicitud.SuplidorId,
            solicitud.PesoLb, solicitud.CostoPorLibra, ct);
        return StatusCode(StatusCodes.Status201Created, entrada);
    }
}
