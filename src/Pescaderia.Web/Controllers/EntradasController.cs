using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Entrada de mercancía por peso y existencias (HU-01).</summary>
[Authorize(Policy = Permisos.EntradasVer)]
public class EntradasController : Controller
{
    private readonly EntradaMercanciaService _entradas;
    private readonly ProductoService _productos;
    private readonly SuplidorService _suplidores;
    private readonly ListadosService _listados;

    public EntradasController(EntradaMercanciaService entradas, ProductoService productos, SuplidorService suplidores,
        ListadosService listados)
    {
        _entradas = entradas;
        _productos = productos;
        _suplidores = suplidores;
        _listados = listados;
    }

    public async Task<IActionResult> Index(string? texto, int? pagina) => View(new EntradasIndexViewModel
    {
        Texto = texto,
        Entradas = await _listados.EntradasAsync(texto, pagina),
        Existencias = await _entradas.ExistenciasAsync()
    });

    [HttpGet]
    [Authorize(Policy = Permisos.EntradasCrear)]
    public async Task<IActionResult> Crear() => View(await CargarListas(new EntradaFormViewModel()));

    [HttpPost]
    [Authorize(Policy = Permisos.EntradasCrear)]
    public async Task<IActionResult> Crear(EntradaFormViewModel model)
    {
        if (!ModelState.IsValid) return View(await CargarListas(model));
        try
        {
            var e = await _entradas.RegistrarAsync(model.ProductoId!.Value, model.SuplidorId!.Value, model.PesoLb!.Value, model.CostoPorLibra!.Value);
            TempData["Ok"] = $"Entrada registrada: {e.PesoLb:N2} lb de {e.Producto} (lote {e.CodigoLote}). El inventario fue actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DomainException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await CargarListas(model));
        }
    }

    private async Task<EntradaFormViewModel> CargarListas(EntradaFormViewModel model)
    {
        model.Productos = (await _productos.ListarActivosAsync())
            .Select(p => new SelectListItem(p.Nombre, p.Id.ToString())).ToList();
        model.Suplidores = (await _suplidores.ListarActivosAsync())
            .Select(s => new SelectListItem(s.Nombre, s.Id.ToString())).ToList();
        return model;
    }
}
