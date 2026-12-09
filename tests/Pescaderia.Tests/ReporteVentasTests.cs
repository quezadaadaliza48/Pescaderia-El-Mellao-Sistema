using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Reportes;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>HU-13: reporte de ventas por día, semana (lunes a domingo) y mes.</summary>
public class ReporteVentasTests
{
    private sealed class VentasEnMemoria : IVentaRepositorio
    {
        private readonly List<Venta> _ventas;
        public VentasEnMemoria(IEnumerable<Venta> ventas) => _ventas = ventas.ToList();

        public Task AgregarAsync(Venta venta, CancellationToken ct = default) => Task.CompletedTask;
        public Task<Venta?> ObtenerAsync(int id, CancellationToken ct = default) => Task.FromResult<Venta?>(null);
        public Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default) => Task.FromResult<Venta?>(null);
        public void Actualizar(Venta venta) { }
        public Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Venta>>(_ventas
                .Where(v => v.FechaUtc >= desdeUtc && v.FechaUtc < hastaUtc)
                .OrderBy(v => v.FechaUtc).ToList());
    }

    private static readonly Producto Pargo = DominioSprintTests.ConId(new Producto("Pargo", "Pescado", 100m), 1);
    private static readonly Producto Camaron = DominioSprintTests.ConId(new Producto("Camarón", "Mariscos", 200m), 2);

    private static Venta Crear(DateTime fechaLocal, params (Producto Producto, decimal Libras)[] lineas)
    {
        var fechaUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(fechaLocal, DateTimeKind.Unspecified), TimeZoneInfo.Local);
        var venta = new Venta(1, "Ana", fechaUtc);
        foreach (var (producto, libras) in lineas) venta.AgregarLinea(producto, libras);
        return venta;
    }

    private static ReporteVentasService ServicioConDatos() => new(new VentasEnMemoria(new[]
    {
        Crear(new DateTime(2026, 11, 16, 9, 0, 0), (Pargo, 2m)),                     // lunes: 200
        Crear(new DateTime(2026, 11, 17, 10, 0, 0), (Pargo, 1m), (Camaron, 1.5m)),   // martes: 400
        Crear(new DateTime(2026, 11, 17, 15, 0, 0), (Camaron, 1m)),                  // martes: 200
        Crear(new DateTime(2026, 11, 8, 12, 0, 0), (Pargo, 5m)),                     // semana anterior
    }));

    [Fact]
    public void Rango_Diario_EsElMismoDia()
        => Assert.Equal((new DateOnly(2026, 11, 17), new DateOnly(2026, 11, 17)),
            ReporteVentasService.Rango(PeriodoReporte.Diario, new DateOnly(2026, 11, 17)));

    [Theory]
    [InlineData(16)] // lunes
    [InlineData(17)] // martes
    [InlineData(22)] // domingo
    public void Rango_Semanal_VaDeLunesADomingo(int dia)
        => Assert.Equal((new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22)),
            ReporteVentasService.Rango(PeriodoReporte.Semanal, new DateOnly(2026, 11, dia)));

    [Theory]
    [InlineData(2026, 11, 20, 30)]
    [InlineData(2028, 2, 10, 29)]
    public void Rango_Mensual_CubreElMesCompleto(int anio, int mes, int dia, int ultimoDia)
        => Assert.Equal((new DateOnly(anio, mes, 1), new DateOnly(anio, mes, ultimoDia)),
            ReporteVentasService.Rango(PeriodoReporte.Mensual, new DateOnly(anio, mes, dia)));

    [Fact]
    public async Task Semanal_TotalizaIngresosYLibrasSoloDeLaSemana()
    {
        var r = await ServicioConDatos().GenerarAsync(PeriodoReporte.Semanal, new DateOnly(2026, 11, 18));

        Assert.Equal(3, r.CantidadVentas);
        Assert.Equal(800m, r.TotalIngresos);
        Assert.Equal(5.5m, r.TotalLibras);
    }

    [Fact]
    public async Task Semanal_IncluyeTodosLosDiasConCerosParaGraficar()
    {
        var r = await ServicioConDatos().GenerarAsync(PeriodoReporte.Semanal, new DateOnly(2026, 11, 18));

        Assert.Equal(7, r.PorDia.Count);
        var martes = r.PorDia.Single(d => d.Fecha == new DateOnly(2026, 11, 17));
        Assert.Equal(2, martes.CantidadVentas);
        Assert.Equal(600m, martes.Ingresos);
        var miercoles = r.PorDia.Single(d => d.Fecha == new DateOnly(2026, 11, 18));
        Assert.Equal(0, miercoles.CantidadVentas);
        Assert.Equal(0m, miercoles.Ingresos);
    }

    [Fact]
    public async Task PorProducto_SeOrdenaPorIngresosDescendente()
    {
        var r = await ServicioConDatos().GenerarAsync(PeriodoReporte.Semanal, new DateOnly(2026, 11, 18));

        Assert.Equal("Camarón", r.PorProducto[0].Producto);
        Assert.Equal(500m, r.PorProducto[0].Ingresos);
        Assert.Equal("Pargo", r.PorProducto[1].Producto);
        Assert.Equal(3m, r.PorProducto[1].Libras);
    }

    [Fact]
    public async Task Mensual_IncluyeVentasDeTodoElMes()
    {
        var r = await ServicioConDatos().GenerarAsync(PeriodoReporte.Mensual, new DateOnly(2026, 11, 20));

        Assert.Equal(4, r.CantidadVentas);
        Assert.Equal(1300m, r.TotalIngresos);
        Assert.Equal(30, r.PorDia.Count);
    }

    [Fact]
    public async Task SinVentas_DevuelveCeros()
    {
        var r = await ServicioConDatos().GenerarAsync(PeriodoReporte.Diario, new DateOnly(2026, 1, 1));

        Assert.Equal(0, r.CantidadVentas);
        Assert.Equal(0m, r.TotalIngresos);
        Assert.Empty(r.PorProducto);
        Assert.Single(r.PorDia);
    }
}
