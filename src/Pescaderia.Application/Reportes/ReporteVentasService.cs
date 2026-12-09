using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Reportes;

public enum PeriodoReporte
{
    Diario = 1,
    Semanal = 2,
    Mensual = 3
}

public sealed record ReporteVentasDiaDto(DateOnly Fecha, int CantidadVentas, decimal Ingresos, decimal Libras);
public sealed record ReporteVentasProductoDto(string Producto, decimal Libras, decimal Ingresos);
public sealed record ReporteVentasHoraDto(int Hora, int CantidadVentas, decimal Ingresos);
public sealed record ReporteVentasDto(PeriodoReporte Periodo, DateOnly Desde, DateOnly Hasta, int CantidadVentas,
    decimal TotalIngresos, decimal TotalLibras, IReadOnlyList<ReporteVentasDiaDto> PorDia,
    IReadOnlyList<ReporteVentasProductoDto> PorProducto)
{
    /// <summary>Ventas por hora del día (hora local), de la primera a la última hora con actividad o del horario de 7 a 19.</summary>
    public IReadOnlyList<ReporteVentasHoraDto> PorHora { get; init; } = Array.Empty<ReporteVentasHoraDto>();
}

/// <summary>Reporte consolidado de ventas por día, semana (lunes a domingo) o mes (HU-13).</summary>
public class ReporteVentasService
{
    private readonly IVentaRepositorio _ventas;

    public ReporteVentasService(IVentaRepositorio ventas) => _ventas = ventas;

    public async Task<ReporteVentasDto> GenerarAsync(PeriodoReporte periodo, DateOnly fecha, CancellationToken ct = default)
    {
        var (desde, hasta) = Rango(periodo, fecha);
        var (desdeUtc, _) = VentaService.RangoUtc(desde);
        var (_, hastaUtc) = VentaService.RangoUtc(hasta);
        // Las ventas devueltas (delivery) no cuentan como ingreso.
        var ventas = (await _ventas.ListarEntreAsync(desdeUtc, hastaUtc, ct))
            .Where(v => v.Estado == EstadoVenta.Completada).ToList();

        var porFecha = ventas
            .GroupBy(v => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(v.FechaUtc, DateTimeKind.Utc), TimeZoneInfo.Local)))
            .ToDictionary(g => g.Key);

        // Se incluyen todos los días del período (con ceros) para que el reporte sirva directamente para graficar.
        var porDia = new List<ReporteVentasDiaDto>();
        for (var dia = desde; dia <= hasta; dia = dia.AddDays(1))
        {
            if (porFecha.TryGetValue(dia, out var g))
                porDia.Add(new ReporteVentasDiaDto(dia, g.Count(), g.Sum(v => v.Total),
                    g.SelectMany(v => v.Detalles).Sum(d => d.PesoLb)));
            else
                porDia.Add(new ReporteVentasDiaDto(dia, 0, 0m, 0m));
        }

        var porProducto = ventas
            .SelectMany(v => v.Detalles)
            .GroupBy(d => d.ProductoNombre)
            .Select(g => new ReporteVentasProductoDto(g.Key, g.Sum(d => d.PesoLb), g.Sum(d => d.Subtotal)))
            .OrderByDescending(x => x.Ingresos)
            .ToList();

        var porHoraDict = ventas
            .GroupBy(v => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(v.FechaUtc, DateTimeKind.Utc), TimeZoneInfo.Local).Hour)
            .ToDictionary(g => g.Key, g => (Cantidad: g.Count(), Ingresos: g.Sum(v => v.Total)));
        var horaMin = Math.Min(7, porHoraDict.Count > 0 ? porHoraDict.Keys.Min() : 7);
        var horaMax = Math.Max(19, porHoraDict.Count > 0 ? porHoraDict.Keys.Max() : 19);
        var porHora = new List<ReporteVentasHoraDto>();
        for (var h = horaMin; h <= horaMax; h++)
            porHora.Add(porHoraDict.TryGetValue(h, out var datos)
                ? new ReporteVentasHoraDto(h, datos.Cantidad, datos.Ingresos)
                : new ReporteVentasHoraDto(h, 0, 0m));

        return new ReporteVentasDto(periodo, desde, hasta, ventas.Count, ventas.Sum(v => v.Total),
            porProducto.Sum(p => p.Libras), porDia, porProducto)
        {
            PorHora = porHora
        };
    }

    /// <summary>Diario: el día; semanal: lunes a domingo de la semana de la fecha; mensual: el mes completo.</summary>
    public static (DateOnly Desde, DateOnly Hasta) Rango(PeriodoReporte periodo, DateOnly fecha)
    {
        switch (periodo)
        {
            case PeriodoReporte.Semanal:
                var lunes = fecha.AddDays(-(((int)fecha.DayOfWeek + 6) % 7));
                return (lunes, lunes.AddDays(6));
            case PeriodoReporte.Mensual:
                var primero = new DateOnly(fecha.Year, fecha.Month, 1);
                return (primero, primero.AddMonths(1).AddDays(-1));
            default:
                return (fecha, fecha);
        }
    }
}
