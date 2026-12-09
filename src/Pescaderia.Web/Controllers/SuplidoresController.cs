using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Directorio de suplidores (HU-14). Acceso por permisos (HU-10).</summary>
[Authorize(Policy = Permisos.SuplidoresVer)]
public class SuplidoresController : Controller
{
    private readonly SuplidorService _suplidores;
    private readonly ListadosService _listados;

    public SuplidoresController(SuplidorService suplidores, ListadosService listados)
    {
        _suplidores = suplidores;
        _listados = listados;
    }

    public async Task<IActionResult> Index(string? texto, int? pagina)
        => View(new ListadoViewModel<SuplidorDto>
        {
            Texto = texto,
            Pagina = await _listados.SuplidoresAsync(texto, pagina)
        });

    [HttpGet]
    [Authorize(Policy = Permisos.SuplidoresCrear)]
    public IActionResult Crear() => View(new SuplidorFormViewModel());

    [HttpPost]
    [Authorize(Policy = Permisos.SuplidoresCrear)]
    public async Task<IActionResult> Crear(SuplidorFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _suplidores.CrearAsync(model.Nombre, model.Telefono, model.Correo, model.Direccion);
            TempData["Ok"] = $"Suplidor '{model.Nombre}' guardado.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Policy = Permisos.SuplidoresEditar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var s = await _suplidores.ObtenerAsync(id);
            return View(new SuplidorFormViewModel
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Telefono = s.Telefono,
                Correo = s.Correo,
                Direccion = s.Direccion
            });
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.SuplidoresEditar)]
    public async Task<IActionResult> Editar(int id, SuplidorFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(model);
        try
        {
            var s = await _suplidores.ActualizarAsync(id, model.Nombre, model.Telefono, model.Correo, model.Direccion);
            TempData["Ok"] = $"Suplidor '{s.Nombre}' actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>
    /// Elimina un suplidor. Si ya tiene entradas de mercancía no se puede borrar (se perdería el origen de los lotes):
    /// el mensaje indica que debe desactivarlo.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permisos.SuplidoresEliminar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var nombre = (await _suplidores.ObtenerAsync(id)).Nombre;
            await _suplidores.EliminarAsync(id);
            TempData["Ok"] = $"Suplidor '{nombre}' eliminado.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Un suplidor inactivo no aparece al registrar nuevas entradas de mercancía.</summary>
    [HttpPost]
    [Authorize(Policy = Permisos.SuplidoresEditar)]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        try
        {
            var s = await _suplidores.CambiarEstadoAsync(id, activo);
            TempData["Ok"] = activo ? $"Suplidor '{s.Nombre}' activado." : $"Suplidor '{s.Nombre}' desactivado.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }
}
