using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;

namespace Pescaderia.Api.Controllers;

/// <summary>Directorio de suplidores (HU-14). Acceso por permisos (HU-10).</summary>
[ApiController]
[Route("api/suplidores")]
public class SuplidoresController : ControllerBase
{
    private readonly SuplidorService _suplidores;
    private readonly ListadosService _listados;

    public SuplidoresController(SuplidorService suplidores, ListadosService listados)
    {
        _suplidores = suplidores;
        _listados = listados;
    }

    [HttpGet]
    [Authorize(Policy = Permisos.SuplidoresVer)]
    public async Task<ActionResult<Pagina<SuplidorDto>>> Listar(string? texto, int? pagina, int? tamano, CancellationToken ct)
        => Ok(await _listados.SuplidoresAsync(texto, pagina, tamano, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = Permisos.SuplidoresVer)]
    public async Task<ActionResult<SuplidorDto>> Obtener(int id, CancellationToken ct)
        => Ok(await _suplidores.ObtenerAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Permisos.SuplidoresCrear)]
    public async Task<ActionResult<SuplidorDto>> Crear(SuplidorSolicitud solicitud, CancellationToken ct)
    {
        var suplidor = await _suplidores.CrearAsync(solicitud.Nombre, solicitud.Telefono, solicitud.Correo, solicitud.Direccion, ct);
        return CreatedAtAction(nameof(Obtener), new { id = suplidor.Id }, suplidor);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.SuplidoresEditar)]
    public async Task<ActionResult<SuplidorDto>> Actualizar(int id, SuplidorSolicitud solicitud, CancellationToken ct)
        => Ok(await _suplidores.ActualizarAsync(id, solicitud.Nombre, solicitud.Telefono, solicitud.Correo, solicitud.Direccion, ct));

    /// <summary>
    /// Elimina un suplidor. Si ya tiene entradas de mercancía responde 400: se debe desactivar para conservar el origen de sus lotes.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.SuplidoresEliminar)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await _suplidores.EliminarAsync(id, ct);
        return NoContent();
    }

    /// <summary>Un suplidor inactivo no aparece al registrar nuevas entradas de mercancía.</summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = Permisos.SuplidoresEditar)]
    public async Task<ActionResult<SuplidorDto>> CambiarEstado(int id, EstadoSolicitud solicitud, CancellationToken ct)
        => Ok(await _suplidores.CambiarEstadoAsync(id, solicitud.Activo, ct));
}
