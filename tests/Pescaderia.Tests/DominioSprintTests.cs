using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>Reglas de dominio del Sprint 1: HU-03, HU-02, HU-08, HU-10, HU-14 y HU-01.</summary>
public class DominioSprintTests
{
    internal static T ConId<T>(T entidad, int id) where T : EntidadBase
    {
        typeof(EntidadBase).GetProperty(nameof(EntidadBase.Id))!.SetValue(entidad, id);
        return entidad;
    }

    // ---- HU-03: precio = costo x (1 + % ganancia)
    [Theory]
    [InlineData(100, 40, 140.00)]
    [InlineData(120, 35, 162.00)]
    [InlineData(280, 30, 364.00)]
    public void CalcularPrecioVenta_AplicaPorcentajeSobreCosto(double costo, double pct, double esperado)
        => Assert.Equal((decimal)esperado, Producto.CalcularPrecioVenta((decimal)costo, (decimal)pct));

    [Fact]
    public void ActualizarPrecioPorCosto_RecalculaPrecioFijo()
    {
        var p = new Producto("Pargo", "Pescado", 100m);
        p.ActualizarPrecioPorCosto(150m, 40m);

        Assert.Equal(150m, p.CostoPorLibra);
        Assert.Equal(40m, p.PorcentajeGanancia);
        Assert.Equal(210m, p.PrecioPorLibra);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-5, 10)]
    [InlineData(100, -1)]
    public void ActualizarPrecioPorCosto_RechazaValoresInvalidos(double costo, double pct)
    {
        var p = new Producto("Pargo", "Pescado", 100m);
        Assert.Throws<DomainException>(() => p.ActualizarPrecioPorCosto((decimal)costo, (decimal)pct));
    }

    // ---- HU-02 / HU-08: venta por peso
    [Fact]
    public void Venta_CalculaSubtotalesYTotal()
    {
        var pargo = ConId(new Producto("Pargo", "Pescado", 120m), 1);
        var camaron = ConId(new Producto("Camarón", "Mariscos", 300m), 2);
        var venta = new Venta(1, "Cajero", DateTime.UtcNow);

        venta.AgregarLinea(pargo, 3.5m);     // 420.00
        venta.AgregarLinea(camaron, 2m);     // 600.00

        Assert.Equal(2, venta.Detalles.Count);
        Assert.Equal(420m, venta.Detalles[0].Subtotal);
        Assert.Equal(1020m, venta.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Venta_RechazaPesoNoPositivo(double peso)
    {
        var p = ConId(new Producto("Pargo", "Pescado", 120m), 1);
        var venta = new Venta(1, "Cajero", DateTime.UtcNow);
        Assert.Throws<DomainException>(() => venta.AgregarLinea(p, (decimal)peso));
    }

    [Fact]
    public void Venta_ConservaElPrecioVigenteAlVender()
    {
        var p = ConId(new Producto("Pargo", "Pescado", 100m), 1);
        var venta = new Venta(1, "Cajero", DateTime.UtcNow);
        venta.AgregarLinea(p, 1m);

        p.ActualizarPrecio(500m); // un cambio posterior no altera el ticket ya emitido

        Assert.Equal(100m, venta.Detalles[0].PrecioPorLibra);
        Assert.Equal(100m, venta.Total);
    }

    [Fact]
    public void Venta_SinCajero_Falla()
        => Assert.Throws<DomainException>(() => new Venta(0, "Cajero", DateTime.UtcNow));

    // ---- HU-10: roles
    [Fact]
    public void SoloElAdministradorPuedeModificarPrecios()
    {
        Assert.True(new Usuario("admin", "Admin", "hash", Rol.Administrador).PuedeModificarPrecios);
        Assert.False(new Usuario("cajero", "Cajero", "hash", Rol.Cajero).PuedeModificarPrecios);
    }

    [Fact]
    public void Usuario_NormalizaNombreUsuario()
        => Assert.Equal("maria", new Usuario("  María ".Replace("í", "i"), "María", "hash", Rol.Cajero).NombreUsuario);

    [Fact]
    public void Usuario_SinPassword_Falla()
        => Assert.Throws<DomainException>(() => new Usuario("a", "A", "", Rol.Cajero));

    // ---- HU-14: suplidores
    [Fact]
    public void Suplidor_NombreObligatorio()
        => Assert.Throws<DomainException>(() => new Suplidor(" ", null, null, null));

    [Fact]
    public void Suplidor_CorreoInvalido_Falla()
        => Assert.Throws<DomainException>(() => new Suplidor("Pescados del Sur", null, "correo-sin-arroba", null));

    [Fact]
    public void Suplidor_GuardaDatosOpcionalesLimpios()
    {
        var s = new Suplidor(" Pescados del Sur ", " 809-555-0101 ", "", null);
        Assert.Equal("Pescados del Sur", s.Nombre);
        Assert.Equal("809-555-0101", s.Telefono);
        Assert.Null(s.Correo);
    }

    // ---- HU-01: entrada por peso
    [Fact]
    public void Lote_GuardaSuplidorYCosto()
    {
        var l = new Lote(1, "L-1", 25m, DateTime.UtcNow, null, 7, 130m);
        Assert.Equal(7, l.SuplidorId);
        Assert.Equal(130m, l.CostoPorLibra);
        Assert.Equal(25m, l.PesoDisponibleLb);
    }

    [Fact]
    public void Lote_RechazaCostoNegativo()
        => Assert.Throws<DomainException>(() => new Lote(1, "L-1", 25m, DateTime.UtcNow, null, 7, -1m));
}
