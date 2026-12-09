using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Catálogo de productos activos con su precio actualizado (HU-09). No expone costos ni márgenes.</summary>
[ApiController]
[Route("api/catalogo")]
[Authorize(Policy = Permisos.VentasCrear)]
public class CatalogoController : ControllerBase
{
    private readonly ProductoService _productos;

    public CatalogoController(ProductoService productos) => _productos = productos;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CatalogoItemDto>>> Listar(string? texto, string? categoria, CancellationToken ct)
    {
        IEnumerable<ProductoDto> consulta = await _productos.ListarActivosAsync(ct);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(t, StringComparison.OrdinalIgnoreCase)
                                           || p.Categoria.Contains(t, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var c = categoria.Trim();
            consulta = consulta.Where(p => string.Equals(p.Categoria, c, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(consulta
            .OrderBy(p => p.Categoria).ThenBy(p => p.Nombre)
            .Select(p => new CatalogoItemDto(p.Id, p.Nombre, p.Categoria, p.PrecioPorLibra, p.Descripcion))
            .ToList());
    }
}
