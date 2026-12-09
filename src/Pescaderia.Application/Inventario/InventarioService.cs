using Pescaderia.Application.Abstractions;

namespace Pescaderia.Application.Inventario;

/// <summary>
/// Inventario visible en la web (HU-04) con alertas cuando algo se está acabando o ya se agotó (HU-11).
/// Existencia = suma del peso disponible de los lotes; libre = existencia − reservado.
/// </summary>
public class InventarioService
{
    private readonly IProductoRepositorio _productos;
    private readonly ILoteRepositorio _lotes;
    private readonly IReservaRepositorio _reservas;

    public InventarioService(IProductoRepositorio productos, ILoteRepositorio lotes, IReservaRepositorio reservas)
    {
        _productos = productos;
        _lotes = lotes;
        _reservas = reservas;
    }

    /// <summary>
    /// Inventario por producto activo (o inactivo con existencia), con filtros opcionales por texto, categoría y nivel.
    /// Los productos con alerta salen primero.
    /// </summary>
    public async Task<IReadOnlyList<InventarioItemDto>> ConsultarAsync(string? texto = null, string? categoria = null,
        NivelStock? nivel = null, CancellationToken ct = default)
    {
        var items = await ConstruirAsync(ct);

        var t = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        var c = string.IsNullOrWhiteSpace(categoria) ? null : categoria.Trim();

        IEnumerable<InventarioItemDto> filtrado = items;
        if (t is not null) filtrado = filtrado.Where(i => i.Producto.Contains(t, StringComparison.OrdinalIgnoreCase));
        if (c is not null) filtrado = filtrado.Where(i => string.Equals(i.Categoria, c, StringComparison.OrdinalIgnoreCase));
        if (nivel is not null) filtrado = filtrado.Where(i => i.Nivel == nivel);

        return filtrado
            .OrderByDescending(i => i.Nivel)
            .ThenBy(i => i.Categoria, StringComparer.OrdinalIgnoreCase)
            .ThenBy(i => i.Producto, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>Productos agotados o por debajo de su stock mínimo, los agotados primero (HU-11).</summary>
    public async Task<IReadOnlyList<InventarioItemDto>> AlertasAsync(CancellationToken ct = default)
        => (await ConstruirAsync(ct))
            .Where(i => i.Activo && i.RequiereAlerta)
            .OrderByDescending(i => i.Nivel)
            .ThenBy(i => i.Producto, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public async Task<ResumenInventarioDto> ResumenAsync(CancellationToken ct = default)
    {
        var items = await ConstruirAsync(ct);
        var activos = items.Where(i => i.Activo).ToList();
        return new ResumenInventarioDto(
            activos.Count,
            items.Sum(i => i.ExistenciaLb),
            items.Sum(i => i.ReservadoLb),
            items.Sum(i => i.ValorVenta),
            activos.Count(i => i.Nivel == NivelStock.Agotado),
            activos.Count(i => i.Nivel == NivelStock.Bajo));
    }

    /// <summary>Categorías existentes, para el filtro de la pantalla.</summary>
    public async Task<IReadOnlyList<string>> CategoriasAsync(CancellationToken ct = default)
        => (await _productos.ListarAsync(ct))
            .Select(p => p.Categoria)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private async Task<List<InventarioItemDto>> ConstruirAsync(CancellationToken ct)
    {
        var productos = await _productos.ListarAsync(ct);
        var existencias = (await _lotes.ListarExistenciasAsync(ct))
            .GroupBy(e => e.ProductoId)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.PesoDisponibleLb));
        var reservado = await _reservas.SumasReservadasAsync(ct);

        return productos
            .Select(p =>
            {
                var existencia = existencias.TryGetValue(p.Id, out var e) ? e : 0m;
                var reservadoLb = reservado.TryGetValue(p.Id, out var r) ? r : 0m;
                return new InventarioItemDto(p.Id, p.Nombre, p.Categoria, p.Activo, existencia, reservadoLb,
                    p.StockMinimoLb, p.PrecioPorLibra);
            })
            .Where(i => i.Activo || i.ExistenciaLb > 0) // un producto inactivo solo se muestra si aún tiene mercancía
            .ToList();
    }
}
