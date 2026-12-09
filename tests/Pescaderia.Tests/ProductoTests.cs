using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

public class ProductoTests
{
    [Fact]
    public void CalcularPrecio_MultiplicaPrecioPorPesoYRedondea()
    {
        var p = new Producto("Chillo", "Pescado", 180.50m);
        Assert.Equal(451.25m, p.CalcularPrecio(2.5m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalcularPrecio_RechazaPesoNoPositivo(double peso)
        => Assert.Throws<DomainException>(() => new Producto("Chillo", "Pescado", 100m).CalcularPrecio((decimal)peso));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Crear_RechazaPrecioNoPositivo(double precio)
        => Assert.Throws<DomainException>(() => new Producto("Chillo", "Pescado", (decimal)precio));

    [Fact]
    public void ActualizarPrecio_CambiaElPrecio()
    {
        var p = new Producto("Camarón", "Mariscos", 300m);
        p.ActualizarPrecio(320m);
        Assert.Equal(320m, p.PrecioPorLibra);
    }
}
