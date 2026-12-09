using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;
using Pescaderia.Web.Servicios;

namespace Pescaderia.Web.Controllers;

/// <summary>Precios fijos y actualización centralizada por costo + porcentaje (HU-03). Acceso por permisos (HU-10).</summary>
[Authorize(Policy = Permisos.ProductosVer)]
public class ProductosController : Controller
{
    private static readonly string[] CategoriasHabituales = { "Pescado", "Mariscos" };

    private readonly ProductoService _productos;
    private readonly ListadosService _listados;
    private readonly ProductoImagenes _imagenes;

    public ProductosController(ProductoService productos, ListadosService listados, ProductoImagenes imagenes)
    {
        _productos = productos;
        _listados = listados;
        _imagenes = imagenes;
    }

    public async Task<IActionResult> Index(string? texto, int? pagina)
        => View(new ListadoViewModel<ProductoDto>
        {
            Texto = texto,
            Pagina = await _listados.ProductosAsync(texto, pagina)
        });

    [HttpGet]
    [Authorize(Policy = Permisos.ProductosCrear)]
    public async Task<IActionResult> Crear() => View(await ConCategorias(new ProductoFormViewModel()));

    [HttpPost]
    [Authorize(Policy = Permisos.ProductosCrear)]
    public async Task<IActionResult> Crear(ProductoFormViewModel model)
    {
        if (!ModelState.IsValid) return View(await ConCategorias(model));
        try
        {
            var creado = await _productos.CrearConCostoAsync(model.Nombre, model.Categoria, model.CostoPorLibra!.Value, model.PorcentajeGanancia!.Value);
            if (model.StockMinimoLb is not null || !string.IsNullOrWhiteSpace(model.Descripcion))
                await _productos.ActualizarAsync(creado.Id, creado.Nombre, creado.Categoria, model.CostoPorLibra!.Value,
                    model.PorcentajeGanancia!.Value, model.StockMinimoLb ?? 0m, model.Descripcion);
            TempData["Ok"] = $"Producto '{model.Nombre}' registrado.";
            if (model.Imagen is { Length: > 0 })
            {
                try { await _imagenes.GuardarAsync(creado.Id, model.Imagen); }
                catch (DomainException ex)
                {
                    // El producto ya quedó registrado; solo la imagen no se pudo guardar.
                    TempData["Ok"] = null;
                    TempData["Error"] = $"Producto '{model.Nombre}' registrado, pero la imagen no se guardó: {ex.Message}";
                }
            }
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ConCategorias(model));
        }
    }

    [HttpGet]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var p = await _productos.ObtenerAsync(id);
            return View(await ConCategorias(new ProductoFormViewModel
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                CostoPorLibra = p.CostoPorLibra > 0 ? p.CostoPorLibra : null,
                PorcentajeGanancia = p.PorcentajeGanancia,
                StockMinimoLb = p.StockMinimoLb,
                Descripcion = p.Descripcion,
                ImagenActualUrl = _imagenes.Url(p.Id)
            }));
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<IActionResult> Editar(int id, ProductoFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(await ConCategorias(model));
        try
        {
            var p = await _productos.ActualizarAsync(id, model.Nombre, model.Categoria, model.CostoPorLibra!.Value,
                model.PorcentajeGanancia!.Value, model.StockMinimoLb ?? 0m, model.Descripcion);
            TempData["Ok"] = $"Producto '{p.Nombre}' actualizado. Precio de venta: RD$ {p.PrecioPorLibra:N2} por libra.";
            if (model.QuitarImagen) _imagenes.Eliminar(id);
            if (model.Imagen is { Length: > 0 })
            {
                try { await _imagenes.GuardarAsync(id, model.Imagen); }
                catch (DomainException ex)
                {
                    TempData["Ok"] = null;
                    TempData["Error"] = $"Producto '{p.Nombre}' actualizado, pero la imagen no se guardó: {ex.Message}";
                }
            }
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ConCategorias(model));
        }
    }

    /// <summary>Activa o desactiva un producto: un producto inactivo no se vende ni se recibe.</summary>
    [HttpPost]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        try
        {
            var p = await _productos.CambiarEstadoAsync(id, activo);
            TempData["Ok"] = activo ? $"Producto '{p.Nombre}' activado." : $"Producto '{p.Nombre}' desactivado.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProductoFormViewModel> ConCategorias(ProductoFormViewModel model)
    {
        var usadas = (await _productos.ListarAsync()).Select(p => p.Categoria);
        model.CategoriasSugeridas = CategoriasHabituales
            .Concat(usadas)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();
        if (model.Id > 0) model.ImagenActualUrl = _imagenes.Url(model.Id);
        return model;
    }
}
