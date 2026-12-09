using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

public class LoteTests
{
    private static Lote NuevoLote(decimal peso = 50m) => new(1, "L-001", peso, new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc));

    [Fact]
    public void Descontar_ReduceElPesoDisponible()
    {
        var lote = NuevoLote();
        lote.Descontar(12.5m);
        Assert.Equal(37.5m, lote.PesoDisponibleLb);
    }

    [Fact]
    public void Descontar_MasDeLoDisponible_Falla()
        => Assert.Throws<DomainException>(() => NuevoLote(10m).Descontar(11m));

    [Fact]
    public void Crear_SinPeso_Falla()
        => Assert.Throws<DomainException>(() => NuevoLote(0m));

    [Fact]
    public void EstaVencido_SoloDespuesDeLaFecha()
    {
        var entrada = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
        var lote = new Lote(1, "L-002", 10m, entrada, entrada.AddDays(5));
        Assert.False(lote.EstaVencido(entrada.AddDays(4)));
        Assert.True(lote.EstaVencido(entrada.AddDays(6)));
    }
}
