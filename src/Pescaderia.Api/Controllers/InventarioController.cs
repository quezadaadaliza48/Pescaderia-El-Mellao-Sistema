using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Consulta rápida de inventario disponible (HU-04) y alertas de stock mínimo o agotado (HU-11).</summary>
[ApiController]
[Route("api/inventario")]
public class InventarioController : ControllerBase
{
    private readonly EntradaMercanciaService _entradas;
    private readonly ProductoService _productos;
    private readonly InventarioService _inventario;

    public InventarioController(EntradaMercanciaService entradas, ProductoService productos, InventarioService inventario)
    {
        _entradas = entradas;
        _productos = productos;
        _inventario = inventario;
    }

    /// <summary>
    /// Inventario por producto con existencia, reservado, libras libres, stock mínimo y nivel (Normal, Bajo, Agotado).
    /// Filtros opcionales: texto, categoria y nivel. Los productos con alerta salen primero.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = Permisos.InventarioVer)]
    public async Task<ActionResult<IReadOnlyList<InventarioItemDto>>> Listar(string? texto, string? categoria,
        NivelStock? nivel, CancellationToken ct)
        => Ok(await _inventario.ConsultarAsync(texto, categoria, nivel, ct));

    /// <summary>Productos que se están acabando (por debajo del stock mínimo) o agotados (HU-11).</summary>
    [HttpGet("alertas")]
    [Authorize(Policy = Permisos.InventarioVer)]
    public async Task<ActionResult<IReadOnlyList<InventarioItemDto>>> Alertas(CancellationToken ct)
        => Ok(await _inventario.AlertasAsync(ct));

    /// <summary>Totales del inventario: libras, reservado, valor a precio de venta y cantidad de alertas.</summary>
    [HttpGet("resumen")]
    [Authorize(Policy = Permisos.InventarioVer)]
    public async Task<ActionResult<ResumenInventarioDto>> Resumen(CancellationToken ct)
        => Ok(await _inventario.ResumenAsync(ct));

    /// <summary>
    /// Libras disponibles por producto (suma de sus lotes). Incluye los productos activos sin existencias (0 lb).
    /// Requiere el permiso Entradas.Ver; el administrador puede concederlo al rol Cajero en /api/roles.
    /// </summary>
    [HttpGet("existencias")]
    [Authorize(Policy = Permisos.EntradasVer)]
    public async Task<ActionResult<InventarioDto>> Existencias(string? categoria, CancellationToken ct)
    {
        var existencias = (await _entradas.ExistenciasAsync(ct)).ToDictionary(e => e.ProductoId, e => e.PesoDisponibleLb);
        var productos = await _productos.ListarAsync(ct);

        decimal PesoDe(int productoId) => existencias.TryGetValue(productoId, out var peso) ? peso : 0m;

        var filas = productos
            .Where(p => p.Activo || PesoDe(p.Id) > 0)
            .Select(p => new ExistenciaCategoriaDto(p.Id, p.Nombre, p.Categoria, PesoDe(p.Id)));

        var filtro = string.IsNullOrWhiteSpace(categoria) ? null : categoria.Trim();
        if (filtro is not null)
            filas = filas.Where(f => string.Equals(f.Categoria, filtro, StringComparison.OrdinalIgnoreCase));

        var lista = filas.OrderBy(f => f.Categoria).ThenBy(f => f.Producto).ToList();
        return Ok(new InventarioDto(filtro, lista.Sum(f => f.PesoDisponibleLb), lista));
    }
}
