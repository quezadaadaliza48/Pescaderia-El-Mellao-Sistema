using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Reportes;

public sealed record CierreCajeroDto(string Cajero, int Ventas, decimal Total);
public sealed record CierreProductoDto(string Producto, decimal Libras, decimal Total);
public sealed record CierreCajaDto(DateOnly Fecha, int CantidadVentas, decimal TotalIngresos, decimal TotalLibras,
    IReadOnlyList<CierreCajeroDto> PorCajero, IReadOnlyList<CierreProductoDto> PorProducto);

/// <summary>Resumen diario de ingresos y cierre de caja (HU-05).</summary>
public class CierreCajaService
{
    private readonly IVentaRepositorio _ventas;

    public CierreCajaService(IVentaRepositorio ventas) => _ventas = ventas;

    public async Task<CierreCajaDto> GenerarAsync(DateOnly fecha, CancellationToken ct = default)
    {
        var (desde, hasta) = VentaService.RangoUtc(fecha);
        // Las ventas devueltas (delivery) no cuentan como ingreso.
        var ventas = (await _ventas.ListarEntreAsync(desde, hasta, ct))
            .Where(v => v.Estado == EstadoVenta.Completada).ToList();

        var porCajero = ventas
            .GroupBy(v => v.CajeroNombre)
            .Select(g => new CierreCajeroDto(g.Key, g.Count(), g.Sum(v => v.Total)))
            .OrderByDescending(x => x.Total)
            .ToList();

        var porProducto = ventas
            .SelectMany(v => v.Detalles)
            .GroupBy(d => d.ProductoNombre)
            .Select(g => new CierreProductoDto(g.Key, g.Sum(d => d.PesoLb), g.Sum(d => d.Subtotal)))
            .OrderByDescending(x => x.Total)
            .ToList();

        return new CierreCajaDto(fecha, ventas.Count, ventas.Sum(v => v.Total),
            porProducto.Sum(p => p.Libras), porCajero, porProducto);
    }
}
