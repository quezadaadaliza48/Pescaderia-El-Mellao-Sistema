using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Productos;

public class ProductoService
{
    private readonly IProductoRepositorio _productos;
    private readonly IUnitOfWork _uow;

    public ProductoService(IProductoRepositorio productos, IUnitOfWork uow)
    {
        _productos = productos;
        _uow = uow;
    }

    public async Task<IReadOnlyList<ProductoDto>> ListarAsync(CancellationToken ct = default)
        => (await _productos.ListarAsync(ct)).Select(ProductoDto.Desde).ToList();

    public async Task<ProductoDto> CrearAsync(string nombre, string categoria, decimal precioPorLibra, CancellationToken ct = default)
    {
        var producto = new Producto(nombre, categoria, precioPorLibra);
        await _productos.AgregarAsync(producto, ct);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    public async Task<decimal> CalcularPrecioAsync(int productoId, decimal pesoLb, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(productoId, ct)
            ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");
        return producto.CalcularPrecio(pesoLb);
    }

    public async Task<ProductoDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
        return ProductoDto.Desde(producto);
    }

    /// <summary>Crea un producto calculando su precio fijo a partir del costo y el porcentaje de ganancia (HU-03).</summary>
    public async Task<ProductoDto> CrearConCostoAsync(string nombre, string categoria, decimal costoPorLibra, decimal porcentajeGanancia, CancellationToken ct = default)
    {
        await ValidarNombreUnicoAsync(nombre, null, ct);

        var producto = new Producto(nombre, categoria, Producto.CalcularPrecioVenta(costoPorLibra, porcentajeGanancia));
        producto.ActualizarPrecioPorCosto(costoPorLibra, porcentajeGanancia);
        await _productos.AgregarAsync(producto, ct);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>Actualiza el costo y/o el porcentaje: las ventas siguientes usan el nuevo precio fijo (HU-03).</summary>
    public async Task<ProductoDto> ActualizarPreciosAsync(int id, decimal costoPorLibra, decimal porcentajeGanancia, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
        producto.ActualizarPrecioPorCosto(costoPorLibra, porcentajeGanancia);
        _productos.Actualizar(producto);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>Edita nombre, categoría, costo y porcentaje en una sola operación; el precio de venta se recalcula (HU-03).</summary>
    public async Task<ProductoDto> ActualizarAsync(int id, string nombre, string categoria, decimal costoPorLibra,
        decimal porcentajeGanancia, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");

        await ValidarNombreUnicoAsync(nombre, id, ct);

        producto.ActualizarDatos(nombre, categoria);
        producto.ActualizarPrecioPorCosto(costoPorLibra, porcentajeGanancia);
        _productos.Actualizar(producto);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>
    /// Igual que la edición normal, pero además fija el stock mínimo (HU-11) y la descripción del catálogo (HU-09).
    /// </summary>
    public async Task<ProductoDto> ActualizarAsync(int id, string nombre, string categoria, decimal costoPorLibra,
        decimal porcentajeGanancia, decimal stockMinimoLb, string? descripcion, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");

        await ValidarNombreUnicoAsync(nombre, id, ct);

        producto.ActualizarDatos(nombre, categoria);
        producto.ActualizarPrecioPorCosto(costoPorLibra, porcentajeGanancia);
        producto.ActualizarStockMinimo(stockMinimoLb);
        producto.ActualizarDescripcion(descripcion);
        _productos.Actualizar(producto);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>Define solo el stock mínimo de un producto (HU-11).</summary>
    public async Task<ProductoDto> ActualizarStockMinimoAsync(int id, decimal stockMinimoLb, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
        producto.ActualizarStockMinimo(stockMinimoLb);
        _productos.Actualizar(producto);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>Productos que se pueden vender o recibir (los activos).</summary>
    public async Task<IReadOnlyList<ProductoDto>> ListarActivosAsync(CancellationToken ct = default)
        => (await _productos.ListarAsync(ct)).Where(p => p.Activo).Select(ProductoDto.Desde).ToList();

    public async Task<ProductoDto> CambiarEstadoAsync(int id, bool activo, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
        if (activo) producto.Activar(); else producto.Desactivar();
        _productos.Actualizar(producto);
        await _uow.GuardarCambiosAsync(ct);
        return ProductoDto.Desde(producto);
    }

    /// <summary>No permite dos productos con el mismo nombre (sin distinguir mayúsculas).</summary>
    private async Task ValidarNombreUnicoAsync(string? nombre, int? excluirId, CancellationToken ct)
    {
        var buscado = (nombre ?? string.Empty).Trim();
        if (buscado.Length == 0) return; // el nombre obligatorio lo valida el dominio

        var existentes = await _productos.ListarAsync(ct);
        if (existentes.Any(p => p.Id != excluirId && string.Equals(p.Nombre, buscado, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException("Ya existe un producto con ese nombre.");
    }
}
