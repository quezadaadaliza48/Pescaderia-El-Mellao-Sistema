using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;

namespace Pescaderia.Api.Controllers;

/// <summary>Productos con precio fijo = costo × (1 + % ganancia) (HU-03). Acceso por permisos (HU-10).</summary>
[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly ProductoService _productos;
    private readonly ListadosService _listados;

    public ProductosController(ProductoService productos, ListadosService listados)
    {
        _productos = productos;
        _listados = listados;
    }

    /// <summary>Listado con búsqueda (nombre o categoría) y paginación.</summary>
    [HttpGet]
    [Authorize(Policy = Permisos.ProductosVer)]
    public async Task<ActionResult<Pagina<ProductoDto>>> Listar(string? texto, int? pagina, int? tamano, CancellationToken ct)
        => Ok(await _listados.ProductosAsync(texto, pagina, tamano, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = Permisos.ProductosVer)]
    public async Task<ActionResult<ProductoDto>> Obtener(int id, CancellationToken ct)
        => Ok(await _productos.ObtenerAsync(id, ct));

    /// <summary>Crea el producto y calcula su precio de venta a partir del costo y el porcentaje.</summary>
    [HttpPost]
    [Authorize(Policy = Permisos.ProductosCrear)]
    public async Task<ActionResult<ProductoDto>> Crear(ProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = await _productos.CrearConCostoAsync(solicitud.Nombre, solicitud.Categoria,
            solicitud.CostoPorLibra, solicitud.PorcentajeGanancia, ct);
        if (solicitud.StockMinimoLb is not null || solicitud.Descripcion is not null)
            producto = await _productos.ActualizarAsync(producto.Id, producto.Nombre, producto.Categoria,
                solicitud.CostoPorLibra, solicitud.PorcentajeGanancia, solicitud.StockMinimoLb ?? 0m, solicitud.Descripcion, ct);
        return CreatedAtAction(nameof(Obtener), new { id = producto.Id }, producto);
    }

    /// <summary>Edita nombre, categoría, costo y porcentaje; el precio se recalcula y las ventas siguientes lo usan.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<ActionResult<ProductoDto>> Actualizar(int id, ProductoSolicitud solicitud, CancellationToken ct)
    {
        var actual = await _productos.ObtenerAsync(id, ct);
        return Ok(await _productos.ActualizarAsync(id, solicitud.Nombre, solicitud.Categoria,
            solicitud.CostoPorLibra, solicitud.PorcentajeGanancia,
            solicitud.StockMinimoLb ?? actual.StockMinimoLb,
            solicitud.Descripcion ?? actual.Descripcion, ct));
    }

    /// <summary>Un producto inactivo no se vende ni se recibe como mercancía.</summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = Permisos.ProductosEditar)]
    public async Task<ActionResult<ProductoDto>> CambiarEstado(int id, EstadoSolicitud solicitud, CancellationToken ct)
        => Ok(await _productos.CambiarEstadoAsync(id, solicitud.Activo, ct));
}
