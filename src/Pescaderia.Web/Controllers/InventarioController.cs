using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Inventario visible en la web (HU-04) con alertas de stock bajo o agotado (HU-11).</summary>
[Authorize(Policy = Permisos.InventarioVer)]
public class InventarioController : Controller
{
    private readonly InventarioService _inventario;
    private readonly ProductoService _productos;
    private readonly IAuthorizationService _autorizacion;

    public InventarioController(InventarioService inventario, ProductoService productos, IAuthorizationService autorizacion)
    {
        _autorizacion = autorizacion;
        _inventario = inventario;
        _productos = productos;
    }

    public async Task<IActionResult> Index(string? texto, string? categoria, NivelStock? nivel)
    {
        var puedeEditar = (await _autorizacion.AuthorizeAsync(User, null, Permisos.ProductosEditar)).Succeeded;

        return View(new InventarioViewModel
        {
            Items = await _inventario.ConsultarAsync(texto, categoria, nivel),
            Resumen = await _inventario.ResumenAsync(),
            Categorias = await _inventario.CategoriasAsync(),
            Texto = texto,
            Categoria = categoria,
            Nivel = nivel,
            PuedeEditarMinimo = puedeEditar
        });
    }

    /// <summary>Cambia el stock mínimo de un producto desde la propia pantalla de inventario.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<IActionResult> FijarMinimo(int id, decimal minimo)
    {
        try
        {
            var p = await _productos.ActualizarStockMinimoAsync(id, minimo);
            TempData["Ok"] = $"Stock mínimo de '{p.Nombre}': {p.StockMinimoLb:N2} lb.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
