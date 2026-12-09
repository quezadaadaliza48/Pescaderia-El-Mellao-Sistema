using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>
/// Lote 5: salida de inventario por FIFO (HU-19), ventas que nunca dejan el stock en negativo, devolución que regresa
/// el peso a su lote, nombre del cliente en la factura, inventario visible (HU-04) y alertas de stock bajo (HU-11).
/// </summary>
public class Lote5Tests
{
    private sealed class Memoria : IProductoRepositorio, IVentaRepositorio, ILoteRepositorio, IReservaRepositorio, IUnitOfWork
    {
        public List<Producto> Productos { get; } = new();
        public List<Venta> Ventas { get; } = new();
        public List<Lote> Lotes { get; } = new();
        public List<SalidaLote> Salidas { get; } = new();
        public List<Reserva> Reservas { get; } = new();
        public int Guardados { get; private set; }

        // Producto
        public Task<IReadOnlyList<Producto>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Producto>>(Productos.ToList());
        public Task<Producto?> ObtenerAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Productos.FirstOrDefault(p => p.Id == id));
        public Task AgregarAsync(Producto producto, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(producto, Productos.Count + 1);
            Productos.Add(producto);
            return Task.CompletedTask;
        }
        public void Actualizar(Producto producto) { }
        public void Eliminar(Producto producto) => Productos.Remove(producto);

        // Venta
        public Task AgregarAsync(Venta venta, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(venta, Ventas.Count + 1);
            Ventas.Add(venta);
            return Task.CompletedTask;
        }
        Task<Venta?> IVentaRepositorio.ObtenerAsync(int id, CancellationToken ct) => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default) => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Venta>>(Ventas.ToList());
        public void Actualizar(Venta venta) { }

        // Lote
        public Task AgregarAsync(Lote lote, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(lote, Lotes.Count + 1);
            Lotes.Add(lote);
            return Task.CompletedTask;
        }
        Task<Lote?> ILoteRepositorio.ObtenerAsync(int id, CancellationToken ct) => Task.FromResult(Lotes.FirstOrDefault(l => l.Id == id));
        public Task<IReadOnlyList<EntradaDto>> ListarEntradasRecientesAsync(int cantidad, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EntradaDto>>(new List<EntradaDto>());
        public Task<IReadOnlyList<ExistenciaDto>> ListarExistenciasAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ExistenciaDto>>(Lotes.GroupBy(l => l.ProductoId)
                .Select(g => new ExistenciaDto(g.Key, "p", g.Sum(l => l.PesoDisponibleLb))).ToList());
        public void Actualizar(Lote lote) { }
        public void Eliminar(Lote lote) => Lotes.Remove(lote);
        public Task<IReadOnlyList<Lote>> ListarDisponiblesFifoAsync(int productoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Lote>>(Lotes.Where(l => l.ProductoId == productoId && l.PesoDisponibleLb > 0)
                .OrderBy(l => l.FechaEntradaUtc).ThenBy(l => l.Id).ToList());
        public Task AgregarSalidaAsync(SalidaLote salida, CancellationToken ct = default) { Salidas.Add(salida); return Task.CompletedTask; }
        public Task<IReadOnlyList<SalidaLote>> ListarSalidasDeVentaAsync(int ventaId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<SalidaLote>>(Salidas.Where(s => s.Venta is { Id: var id } && id == ventaId).ToList());

        // Reserva
        public Task AgregarAsync(Reserva reserva, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(reserva, Reservas.Count + 1);
            Reservas.Add(reserva);
            return Task.CompletedTask;
        }
        Task<Reserva?> IReservaRepositorio.ObtenerAsync(int id, CancellationToken ct) => Task.FromResult(Reservas.FirstOrDefault(r => r.Id == id));
        public Task<IReadOnlyList<Reserva>> ListarAsync(EstadoReserva? estado, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Reserva>>(Reservas.Where(r => estado is null || r.Estado == estado).ToList());
        public Task<decimal> SumaReservadaAsync(int productoId, CancellationToken ct = default)
            => Task.FromResult(Reservas.Where(r => r.ProductoId == productoId && r.EstaActiva).Sum(r => r.PesoLb));
        public Task<IReadOnlyDictionary<int, decimal>> SumasReservadasAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyDictionary<int, decimal>>(Reservas.Where(r => r.EstaActiva)
                .GroupBy(r => r.ProductoId).ToDictionary(g => g.Key, g => g.Sum(r => r.PesoLb)));
        public void Actualizar(Reserva reserva) { }
        public void Eliminar(Reserva reserva) => Reservas.Remove(reserva);

        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    private static async Task<ProductoDto> NuevoProductoAsync(Memoria m, string nombre = "Pargo", decimal minimo = 0m)
    {
        var p = await new ProductoService(m, m).CrearConCostoAsync(nombre, "Pescado", 100m, 20m); // 120.00 por libra
        if (minimo > 0) await new ProductoService(m, m).ActualizarStockMinimoAsync(p.Id, minimo);
        return p;
    }

    private static Task<Lote> ConLoteAsync(Memoria m, int productoId, decimal libras, int haceDias)
    {
        var lote = new Lote(productoId, $"L-{m.Lotes.Count + 1}-{haceDias}d", libras, DateTime.UtcNow.AddDays(-haceDias));
        return m.AgregarAsync(lote).ContinueWith(_ => lote);
    }

    private static LineaVentaSolicitud Linea(int productoId, decimal libras) => new(productoId, libras);

    // ------------------------------------------------------------ FIFO (HU-19)
    [Fact]
    public async Task Venta_DescuentaDelLoteMasAntiguoPrimero()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var nuevo = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);   // se agrega primero, pero es más nuevo
        var viejo = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 5);

        await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 4m) });

        Assert.Equal(6m, viejo.PesoDisponibleLb);
        Assert.Equal(10m, nuevo.PesoDisponibleLb);
    }

    [Fact]
    public async Task Venta_QueAbarcaVariosLotes_VaciaElAntiguoYSigueConElSiguiente()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var viejo = await ConLoteAsync(m, pargo.Id, 3m, haceDias: 9);
        var medio = await ConLoteAsync(m, pargo.Id, 5m, haceDias: 4);
        var nuevo = await ConLoteAsync(m, pargo.Id, 8m, haceDias: 1);

        var ticket = await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 6m) });

        Assert.Equal(0m, viejo.PesoDisponibleLb);
        Assert.Equal(2m, medio.PesoDisponibleLb);
        Assert.Equal(8m, nuevo.PesoDisponibleLb);
        Assert.Equal(2, m.Salidas.Count);
        Assert.Equal(6m, m.Salidas.Sum(s => s.PesoLb));
        Assert.Equal(2, ticket.Lotes.Count);
        Assert.Equal(720m, ticket.Total);
    }

    [Fact]
    public async Task Venta_ConDosLineasDelMismoProducto_DescuentaLaSumaDeAmbas()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 2);

        await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 3m), Linea(pargo.Id, 4m) });

        Assert.Equal(3m, lote.PesoDisponibleLb);
    }

    // ------------------------------------------------------------ nunca stock negativo
    [Fact]
    public async Task Venta_MayorQueElInventario_SeRechazaYNoCambiaNada()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 5m, haceDias: 1);
        var guardadosAntes = m.Guardados;

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 5.5m) }));

        Assert.Contains("inventario suficiente", ex.Message);
        Assert.Empty(m.Ventas);
        Assert.Empty(m.Salidas);
        Assert.Equal(guardadosAntes, m.Guardados); // no se confirmó ningún cambio
        Assert.Equal(5m, lote.PesoDisponibleLb);
    }

    [Fact]
    public async Task Venta_ProductoSinNingunLote_SeRechaza()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);

        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 1m) }));
        Assert.Empty(m.Ventas);
    }

    [Fact]
    public async Task Venta_ConDosLineasQueJuntasSuperanElInventario_SeRechaza()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 5m, haceDias: 1);

        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 3m), Linea(pargo.Id, 3m) }));

        Assert.Empty(m.Ventas);
        Assert.Equal(5m, lote.PesoDisponibleLb);
    }

    [Fact]
    public async Task Venta_ConUnProductoSinInventario_NoDescuentaElOtro()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m, "Pargo");
        var mero = await NuevoProductoAsync(m, "Mero");
        var lotePargo = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        await ConLoteAsync(m, mero.Id, 1m, haceDias: 1);

        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m), Linea(mero.Id, 3m) }));

        Assert.Equal(10m, lotePargo.PesoDisponibleLb); // todo o nada
        Assert.Empty(m.Salidas);
    }

    [Fact]
    public async Task Venta_VenderExactamenteTodoElInventario_DejaCeroYNoNegativo()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 5m, haceDias: 1);

        await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 5m) });

        Assert.Equal(0m, lote.PesoDisponibleLb);
        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 0.001m) }));
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(0)]
    public async Task Venta_PesoNegativoOCero_SigueRechazandose(double peso)
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 5m, haceDias: 1);

        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, (decimal)peso) }));
        Assert.Equal(5m, lote.PesoDisponibleLb);
    }

    // ------------------------------------------------------------ devolución regresa el peso a su lote
    [Fact]
    public async Task Devolucion_DeDelivery_DevuelveElPesoALosLotesDeOrigen()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var viejo = await ConLoteAsync(m, pargo.Id, 3m, haceDias: 9);
        var nuevo = await ConLoteAsync(m, pargo.Id, 8m, haceDias: 1);
        var ventas = new VentaService(m, m, m, m);
        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 5m) }, TipoVenta.Delivery, "Calle 1");
        Assert.Equal(0m, viejo.PesoDisponibleLb);
        Assert.Equal(6m, nuevo.PesoDisponibleLb);

        var devuelta = await ventas.DevolverAsync(ticket.Id, "Llegó tarde");

        Assert.True(devuelta.EstaDevuelta);
        Assert.Equal(3m, viejo.PesoDisponibleLb);
        Assert.Equal(8m, nuevo.PesoDisponibleLb);
    }

    [Fact]
    public async Task Devolucion_DeCompraFisica_SeRechazaYNoTocaElInventario()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var ventas = new VentaService(m, m, m, m);
        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 4m) });

        await Assert.ThrowsAsync<DomainException>(() => ventas.DevolverAsync(ticket.Id, "No me gustó"));

        Assert.Equal(6m, lote.PesoDisponibleLb);
    }

    [Fact]
    public async Task Devolucion_DosVeces_NoReponeElPesoDosVeces()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var ventas = new VentaService(m, m, m, m);
        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 4m) }, TipoVenta.Delivery, "Calle 1");

        await ventas.DevolverAsync(ticket.Id, "Motivo");
        await Assert.ThrowsAsync<DomainException>(() => ventas.DevolverAsync(ticket.Id, "Otra vez"));

        Assert.Equal(10m, lote.PesoDisponibleLb);
    }

    [Fact]
    public void Lote_Reponer_NoPuedeSuperarElPesoInicial()
    {
        var lote = DominioSprintTests.ConId(new Lote(1, "L-1", 10m, DateTime.UtcNow), 1);
        lote.Descontar(4m);

        lote.Reponer(4m);
        Assert.Equal(10m, lote.PesoDisponibleLb);
        Assert.Throws<DomainException>(() => lote.Reponer(0.001m));
        Assert.Throws<DomainException>(() => lote.Reponer(-1m));
    }

    // ------------------------------------------------------------ cliente en la factura
    [Fact]
    public async Task Venta_ConCliente_SaleEnElTicket()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var ticket = await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m) },
            TipoVenta.Fisica, null, "  María Pérez  ", "Limpiar el pescado");

        Assert.Equal("María Pérez", ticket.Cliente);
        Assert.Equal("Limpiar el pescado", ticket.Observaciones);
        var guardado = await new VentaService(m, m, m, m).ObtenerTicketAsync(ticket.Id);
        Assert.Equal("María Pérez", guardado!.Cliente);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Venta_SinCliente_NoSePuedeTerminarLaFactura(string? cliente)
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var ex = await Assert.ThrowsAsync<DomainException>(() => new VentaService(m, m, m, m, m).RegistrarAsync(1, "Ana",
            new[] { Linea(pargo.Id, 2m) }, TipoVenta.Fisica, null, cliente, null));

        Assert.Contains("cliente", ex.Message);
        Assert.Empty(m.Ventas);
        Assert.Equal(10m, lote.PesoDisponibleLb);   // nada se descontó
    }

    [Fact]
    public async Task Venta_ClienteDemasiadoLargo_SeRechaza()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        await Assert.ThrowsAsync<DomainException>(() => new VentaService(m, m, m, m).RegistrarAsync(1, "Ana",
            new[] { Linea(pargo.Id, 2m) }, TipoVenta.Fisica, null, new string('x', 121), null));
        Assert.Empty(m.Ventas);
    }

    [Fact]
    public async Task Venta_SobrecargasAnteriores_SiguenFuncionandoConClienteGenerico()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var ticket = await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m) });

        Assert.Equal(Venta.ClienteGenerico, ticket.Cliente);
    }

    // ------------------------------------------------------------ inventario y alertas (HU-04, HU-11)
    [Fact]
    public async Task Inventario_ClasificaNormalBajoYAgotado()
    {
        var m = new Memoria();
        var normal = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        var bajo = await NuevoProductoAsync(m, "Mero", minimo: 10m);
        var agotado = await NuevoProductoAsync(m, "Camarón", minimo: 10m);
        await ConLoteAsync(m, normal.Id, 50m, 1);
        await ConLoteAsync(m, bajo.Id, 8m, 1);
        // "agotado" no tiene lotes

        var items = (await new InventarioService(m, m, m).ConsultarAsync()).ToDictionary(i => i.Producto);

        Assert.Equal(NivelStock.Normal, items["Pargo"].Nivel);
        Assert.Equal(NivelStock.Bajo, items["Mero"].Nivel);
        Assert.Equal(NivelStock.Agotado, items["Camarón"].Nivel);
    }

    [Fact]
    public async Task Inventario_QuedarEnElMinimoExactoYaEsStockBajo()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        await ConLoteAsync(m, p.Id, 10m, 1);

        var item = Assert.Single(await new InventarioService(m, m, m).ConsultarAsync());

        Assert.Equal(NivelStock.Bajo, item.Nivel);
    }

    [Fact]
    public async Task Inventario_SinStockMinimo_SoloAvisaCuandoSeAgota()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo");
        var lote = await ConLoteAsync(m, p.Id, 1m, 1);
        var servicio = new InventarioService(m, m, m);

        Assert.Equal(NivelStock.Normal, Assert.Single(await servicio.ConsultarAsync()).Nivel);
        Assert.Empty(await servicio.AlertasAsync());

        lote.Descontar(1m);
        Assert.Equal(NivelStock.Agotado, Assert.Single(await servicio.AlertasAsync()).Nivel);
    }

    [Fact]
    public async Task Inventario_LoReservadoNoCuentaComoLibre()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo", minimo: 5m);
        await ConLoteAsync(m, p.Id, 20m, 1);
        await m.AgregarAsync(new Reserva(p.Id, "Pargo", "Luis", null, 17m, DateTime.UtcNow.AddDays(1), 1, "Ana"));

        var item = Assert.Single(await new InventarioService(m, m, m).ConsultarAsync());

        Assert.Equal(20m, item.ExistenciaLb);
        Assert.Equal(17m, item.ReservadoLb);
        Assert.Equal(3m, item.DisponibleLb);
        Assert.Equal(NivelStock.Bajo, item.Nivel);
    }

    [Fact]
    public async Task Inventario_ReservaCancelada_NoCuentaComoReservada()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo", minimo: 5m);
        await ConLoteAsync(m, p.Id, 20m, 1);
        var reserva = new Reserva(p.Id, "Pargo", "Luis", null, 17m, DateTime.UtcNow.AddDays(1), 1, "Ana");
        await m.AgregarAsync(reserva);
        reserva.Cancelar("Ya no la quiere", DateTime.UtcNow);

        var item = Assert.Single(await new InventarioService(m, m, m).ConsultarAsync());

        Assert.Equal(0m, item.ReservadoLb);
        Assert.Equal(NivelStock.Normal, item.Nivel);
    }

    [Fact]
    public async Task Inventario_AlertasListanPrimeroLosAgotados()
    {
        var m = new Memoria();
        var bajo = await NuevoProductoAsync(m, "Mero", minimo: 10m);
        var agotado = await NuevoProductoAsync(m, "Camarón", minimo: 10m);
        var normal = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        await ConLoteAsync(m, bajo.Id, 4m, 1);
        await ConLoteAsync(m, normal.Id, 99m, 1);

        var alertas = await new InventarioService(m, m, m).AlertasAsync();

        Assert.Equal(new[] { "Camarón", "Mero" }, alertas.Select(a => a.Producto).ToArray());
    }

    [Fact]
    public async Task Inventario_UnaVentaQueBajaDelMinimo_GeneraLaAlerta()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        await ConLoteAsync(m, p.Id, 30m, 1);
        var inventario = new InventarioService(m, m, m);
        Assert.Empty(await inventario.AlertasAsync());

        await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(p.Id, 22m) });

        var alerta = Assert.Single(await inventario.AlertasAsync());
        Assert.Equal("Pargo", alerta.Producto);
        Assert.Equal(8m, alerta.DisponibleLb);
        Assert.Equal(NivelStock.Bajo, alerta.Nivel);
    }

    [Fact]
    public async Task Inventario_ProductosInactivosSinMercanciaNoSeMuestranNiAlertan()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        await new ProductoService(m, m).CambiarEstadoAsync(p.Id, false);
        var servicio = new InventarioService(m, m, m);

        Assert.Empty(await servicio.ConsultarAsync());
        Assert.Empty(await servicio.AlertasAsync());
    }

    [Fact]
    public async Task Inventario_Filtros_PorTextoCategoriaYNivel()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m, "Pargo", minimo: 10m);
        var camaron = await new ProductoService(m, m).CrearConCostoAsync("Camarón", "Mariscos", 200m, 50m);
        await ConLoteAsync(m, pargo.Id, 3m, 1);
        await ConLoteAsync(m, camaron.Id, 50m, 1);
        var servicio = new InventarioService(m, m, m);

        Assert.Equal("Camarón", Assert.Single(await servicio.ConsultarAsync(texto: "cam")).Producto);
        Assert.Equal("Camarón", Assert.Single(await servicio.ConsultarAsync(categoria: "mariscos")).Producto);
        Assert.Equal("Pargo", Assert.Single(await servicio.ConsultarAsync(nivel: NivelStock.Bajo)).Producto);
        Assert.Empty(await servicio.ConsultarAsync(texto: "langosta"));
    }

    [Fact]
    public async Task Inventario_Resumen_TotalizaLibrasReservasYAlertas()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m, "Pargo", minimo: 10m);   // 120 por lb
        var mero = await NuevoProductoAsync(m, "Mero", minimo: 10m);
        await ConLoteAsync(m, pargo.Id, 5m, 1);   // bajo
        // mero sin lotes: agotado
        await m.AgregarAsync(new Reserva(pargo.Id, "Pargo", "Luis", null, 2m, DateTime.UtcNow.AddDays(1), 1, "Ana"));

        var r = await new InventarioService(m, m, m).ResumenAsync();

        Assert.Equal(2, r.Productos);
        Assert.Equal(5m, r.LibrasEnExistencia);
        Assert.Equal(2m, r.LibrasReservadas);
        Assert.Equal(600m, r.ValorVenta);
        Assert.Equal(1, r.StockBajo);
        Assert.Equal(1, r.Agotados);
        Assert.Equal(2, r.TotalAlertas);
    }

    // ------------------------------------------------------------ stock mínimo y descripción del producto
    [Fact]
    public async Task Producto_StockMinimo_NoAdmiteNegativosYSeGuarda()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m);
        var servicio = new ProductoService(m, m);

        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarStockMinimoAsync(p.Id, -1m));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ActualizarStockMinimoAsync(99, 5m));
        var dto = await servicio.ActualizarStockMinimoAsync(p.Id, 12.5m);

        Assert.Equal(12.5m, dto.StockMinimoLb);
        Assert.Equal(12.5m, (await servicio.ObtenerAsync(p.Id)).StockMinimoLb);
    }

    [Fact]
    public async Task Producto_Editar_ConStockMinimoYDescripcion_LosGuardaYRecalculaElPrecio()
    {
        var m = new Memoria();
        var p = await NuevoProductoAsync(m);
        var servicio = new ProductoService(m, m);

        var dto = await servicio.ActualizarAsync(p.Id, "Pargo rojo", "Pescado", 100m, 50m, 8m, "  Fresco del día  ");

        Assert.Equal("Pargo rojo", dto.Nombre);
        Assert.Equal(150m, dto.PrecioPorLibra);
        Assert.Equal(8m, dto.StockMinimoLb);
        Assert.Equal("Fresco del día", dto.Descripcion);

        var sinDescripcion = await servicio.ActualizarAsync(p.Id, "Pargo rojo", "Pescado", 100m, 50m, 8m, "   ");
        Assert.Null(sinDescripcion.Descripcion);
    }

    [Fact]
    public void Permisos_InventarioVer_EstaEnElCatalogoYLoTienenAdministradorYCajero()
    {
        Assert.Contains(Pescaderia.Application.Seguridad.Permisos.InventarioVer,
            Pescaderia.Application.Seguridad.Permisos.Catalogo.Select(c => c.Nombre));
        Assert.Contains(Pescaderia.Application.Seguridad.Permisos.InventarioVer,
            Pescaderia.Application.Seguridad.Permisos.PorDefecto(Rol.Cajero));
        Assert.Contains(Pescaderia.Application.Seguridad.Permisos.InventarioVer,
            Pescaderia.Application.Seguridad.Permisos.PorDefecto(Rol.Administrador));
    }

    // ------------------------------------------------------------ lo reservado no se puede vender
    /// <summary>Hora local de mañana (más <paramref name="dias"/>) expresada en UTC, para fijar la hora de retiro.</summary>
    private static DateTime RetiroLocal(int hora, int minuto = 0, int dias = 1)
    {
        var local = DateTime.Today.AddDays(dias).AddHours(hora).AddMinutes(minuto);
        return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), TimeZoneInfo.Local);
    }

    private static async Task<Reserva> ConReservaAsync(Memoria m, int productoId, decimal libras, string cliente = "Luis")
    {
        var reserva = new Reserva(productoId, "Pargo", cliente, "8095550101", libras, RetiroLocal(10), 1, "Ana");
        await m.AgregarAsync(reserva);
        return reserva;
    }

    [Fact]
    public async Task Venta_NoPuedeVenderLoQueEstaReservado()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 20m, haceDias: 1);
        await ConReservaAsync(m, pargo.Id, 15m);
        var ventas = new VentaService(m, m, m, m, m);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 6m) }, TipoVenta.Fisica, null, "María", null));

        Assert.Contains("reservadas", ex.Message);
        Assert.Empty(m.Ventas);
        Assert.Equal(20m, lote.PesoDisponibleLb);

        // Lo que sí está libre (20 − 15 = 5 lb) se puede vender.
        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 5m) }, TipoVenta.Fisica, null, "María", null);
        Assert.Equal(600m, ticket.Total);
        Assert.Equal(15m, lote.PesoDisponibleLb);
    }

    [Fact]
    public async Task Venta_ReservaCancelada_LiberaElPesoParaVender()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var reserva = await ConReservaAsync(m, pargo.Id, 10m);
        var ventas = new VentaService(m, m, m, m, m);

        await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 1m) }, TipoVenta.Fisica, null, "María", null));

        reserva.Cancelar("Ya no la quiere", DateTime.UtcNow);

        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 10m) }, TipoVenta.Fisica, null, "María", null);
        Assert.Equal(1200m, ticket.Total);
    }

    [Fact]
    public async Task Inventario_LoReservadoNoSaleDisponibleParaVender()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        await ConReservaAsync(m, pargo.Id, 10m);

        var item = Assert.Single(await new InventarioService(m, m, m).ConsultarAsync());

        Assert.Equal(0m, item.DisponibleLb);
        Assert.Equal(NivelStock.Agotado, item.Nivel);
    }

    // ------------------------------------------------------------ completar reservas
    [Fact]
    public async Task Reserva_Completar_RegistraLaVentaDescuentaElInventarioYLiberaLaReserva()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var reserva = await ConReservaAsync(m, pargo.Id, 6m, "Luis Gómez");
        var ventas = new VentaService(m, m, m, m, m);

        var ticket = await ventas.CompletarReservaAsync(reserva.Id, 1, "Ana");

        Assert.Equal(EstadoReserva.Completada, reserva.Estado);
        Assert.True(reserva.EstaCompletada);
        Assert.Equal("Luis Gómez", ticket.Cliente);
        Assert.Contains("R-000001", ticket.Observaciones);
        Assert.Equal(720m, ticket.Total);                 // 6 lb x 120
        Assert.Equal(4m, lote.PesoDisponibleLb);          // el peso salió del inventario
        Assert.Equal(0m, await ((IReservaRepositorio)m).SumaReservadaAsync(pargo.Id));
        Assert.Single(m.Ventas);
        Assert.Single(m.Salidas);
    }

    [Fact]
    public async Task Reserva_Completar_SoloDescuentaLoPropioYRespetaLasOtrasReservas()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var a = await ConReservaAsync(m, pargo.Id, 6m, "Ana");
        await ConReservaAsync(m, pargo.Id, 4m, "Beto");
        var ventas = new VentaService(m, m, m, m, m);

        await ventas.CompletarReservaAsync(a.Id, 1, "Caja");

        Assert.Equal(4m, lote.PesoDisponibleLb);
        // Las 4 lb que quedan siguen reservadas para Beto: no se pueden vender.
        await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Caja", new[] { Linea(pargo.Id, 1m) }, TipoVenta.Fisica, null, "Cliente", null));
    }

    [Fact]
    public async Task Reserva_Completar_DosVecesCanceladaOInexistente_Falla()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 20m, haceDias: 1);
        var completada = await ConReservaAsync(m, pargo.Id, 2m);
        var cancelada = await ConReservaAsync(m, pargo.Id, 2m);
        cancelada.Cancelar("Ya no la quiere", DateTime.UtcNow);
        var ventas = new VentaService(m, m, m, m, m);

        await ventas.CompletarReservaAsync(completada.Id, 1, "Ana");

        await Assert.ThrowsAsync<DomainException>(() => ventas.CompletarReservaAsync(completada.Id, 1, "Ana"));
        await Assert.ThrowsAsync<DomainException>(() => ventas.CompletarReservaAsync(cancelada.Id, 1, "Ana"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => ventas.CompletarReservaAsync(99, 1, "Ana"));
        Assert.Single(m.Ventas);
    }

    [Fact]
    public async Task Reserva_Completada_NoSePuedeCancelar()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var reserva = await ConReservaAsync(m, pargo.Id, 2m);
        await new VentaService(m, m, m, m, m).CompletarReservaAsync(reserva.Id, 1, "Ana");

        await Assert.ThrowsAsync<DomainException>(() => new ReservaService(m, m, m, m).CancelarAsync(reserva.Id, "Motivo"));
        Assert.Equal(EstadoReserva.Completada, reserva.Estado);
    }

    [Fact]
    public async Task Reserva_Completar_FiltraPorEstadoCompletada()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var reserva = await ConReservaAsync(m, pargo.Id, 2m);
        await ConReservaAsync(m, pargo.Id, 1m);
        await new VentaService(m, m, m, m, m).CompletarReservaAsync(reserva.Id, 1, "Ana");

        var servicio = new ReservaService(m, m, m, m);
        Assert.Equal(reserva.Id, Assert.Single(await servicio.ListarAsync(EstadoReserva.Completada)).Id);
        Assert.True(Assert.Single(await servicio.ListarAsync(EstadoReserva.Completada)).EstaCompletada);
        Assert.Single(await servicio.ListarAsync(EstadoReserva.Activa));
    }

    // ------------------------------------------------------------ teléfono y horario de las reservas
    [Theory]
    [InlineData("8095550101", true)]
    [InlineData("0000000000", true)]
    [InlineData("809-555-0101", false)]
    [InlineData("809 555 0101", false)]
    [InlineData("(809)5550101", false)]
    [InlineData("809555010", false)]
    [InlineData("80955501011", false)]
    [InlineData("80955501ab", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ReservaReglas_Telefono_SoloDiezDigitosSinGuiones(string? telefono, bool valido)
        => Assert.Equal(valido, Pescaderia.Application.Reservas.ReservaReglas.TelefonoValido(telefono));

    [Theory]
    [InlineData(7, 59, false)]
    [InlineData(8, 0, true)]
    [InlineData(12, 30, true)]
    [InlineData(18, 0, true)]
    [InlineData(18, 1, false)]
    [InlineData(23, 0, false)]
    [InlineData(0, 0, false)]
    public void ReservaReglas_Horario_DeLas8AmALas6Pm(int hora, int minuto, bool valido)
        => Assert.Equal(valido, Pescaderia.Application.Reservas.ReservaReglas.HorarioValido(new DateTime(2026, 12, 7, hora, minuto, 0)));

    [Theory]
    [InlineData(9, 0, 11, 0, 0)]      // 9:00 + 2 h = 11:00 el mismo día
    [InlineData(17, 0, 8, 0, 1)]      // 19:00 queda fuera: mañana a las 8:00
    [InlineData(2, 0, 8, 0, 0)]       // 4:00 queda fuera: hoy a las 8:00
    public void ReservaReglas_ProximoHorarioValido_CaeDentroDelHorario(int hora, int minuto, int horaEsperada, int minutoEsperado, int diasEsperados)
    {
        var ahora = new DateTime(2026, 12, 7, hora, minuto, 30);

        var proximo = Pescaderia.Application.Reservas.ReservaReglas.ProximoHorarioValido(ahora);

        Assert.Equal(new DateTime(2026, 12, 7).AddDays(diasEsperados).AddHours(horaEsperada).AddMinutes(minutoEsperado), proximo);
        Assert.True(Pescaderia.Application.Reservas.ReservaReglas.HorarioValido(proximo));
    }

    [Theory]
    [InlineData("809-555-0101")]
    [InlineData("809555010")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Reserva_TelefonoInvalido_NoSeRegistra(string? telefono)
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            new ReservaService(m, m, m, m).CrearAsync(1, "Ana", pargo.Id, "María", telefono, 2m, RetiroLocal(10)));

        Assert.Contains("10 dígitos", ex.Message);
        Assert.Contains("sin guiones", ex.Message);
        Assert.Empty(m.Reservas);
    }

    [Theory]
    [InlineData(7, 59)]
    [InlineData(18, 1)]
    [InlineData(21, 0)]
    public async Task Reserva_FueraDelHorario_NoSeRegistra(int hora, int minuto)
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            new ReservaService(m, m, m, m).CrearAsync(1, "Ana", pargo.Id, "María", "8095550101", 2m, RetiroLocal(hora, minuto)));

        Assert.Contains("8:00", ex.Message);
        Assert.Empty(m.Reservas);
    }

    [Theory]
    [InlineData(8, 0)]
    [InlineData(13, 15)]
    [InlineData(18, 0)]
    public async Task Reserva_DentroDelHorarioYConTelefonoValido_SeRegistra(int hora, int minuto)
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);

        var dto = await new ReservaService(m, m, m, m).CrearAsync(1, "Ana", pargo.Id, "María", " 8095550101 ", 2m, RetiroLocal(hora, minuto));

        Assert.Equal("8095550101", dto.Telefono);
        Assert.Single(m.Reservas);
    }

    // ------------------------------------------------------------ devoluciones (apartado visual)
    [Fact]
    public async Task Devoluciones_ListaSoloLasVentasPorDelivery_YDevolverRegresaElPesoAlInventario()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var ventas = new VentaService(m, m, m, m, m);
        await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m) }, TipoVenta.Fisica, null, "Mostrador", null);
        var delivery = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 3m) }, TipoVenta.Delivery, "Calle 1", "Cliente delivery", null);
        Assert.Equal(5m, lote.PesoDisponibleLb);

        var hoy = DateOnly.FromDateTime(DateTime.Now);
        var lista = await ventas.ListarDeliveryAsync(hoy.AddDays(-1), hoy.AddDays(1));
        Assert.Equal(delivery.Id, Assert.Single(lista).Id);
        Assert.True(lista[0].PuedeDevolverse);

        var devuelto = await ventas.DevolverAsync(delivery.Id, "El cliente no estaba en casa");

        Assert.True(devuelto.EstaDevuelta);
        Assert.Equal(8m, lote.PesoDisponibleLb);      // las 3 lb volvieron al lote
        var despues = await ventas.ListarDeliveryAsync(hoy.AddDays(-1), hoy.AddDays(1));
        Assert.False(Assert.Single(despues).PuedeDevolverse);
        Assert.Equal("El cliente no estaba en casa", despues[0].MotivoDevolucion);
    }

    [Fact]
    public async Task Devoluciones_SinDescripcion_NoSeRegistra_YLaVentaFisicaNoSeDevuelve()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        var lote = await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        var ventas = new VentaService(m, m, m, m, m);
        var fisica = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m) }, TipoVenta.Fisica, null, "Mostrador", null);
        var delivery = await ventas.RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 3m) }, TipoVenta.Delivery, "Calle 1", "Cliente", null);

        await Assert.ThrowsAsync<DomainException>(() => ventas.DevolverAsync(delivery.Id, "   "));
        await Assert.ThrowsAsync<DomainException>(() => ventas.DevolverAsync(fisica.Id, "Motivo"));

        Assert.Equal(5m, lote.PesoDisponibleLb);       // el inventario no cambió
    }

    // ------------------------------------------------------------ historial por hora
    [Fact]
    public async Task Reporte_Diario_IncluyeLasVentasPorHora()
    {
        var m = new Memoria();
        var pargo = await NuevoProductoAsync(m);
        await ConLoteAsync(m, pargo.Id, 10m, haceDias: 1);
        await new VentaService(m, m, m, m, m).RegistrarAsync(1, "Ana", new[] { Linea(pargo.Id, 2m) }, TipoVenta.Fisica, null, "María", null);

        var reporte = await new Pescaderia.Application.Reportes.ReporteVentasService(m)
            .GenerarAsync(Pescaderia.Application.Reportes.PeriodoReporte.Diario, DateOnly.FromDateTime(DateTime.Now));

        Assert.Equal(1, reporte.PorHora.Sum(h => h.CantidadVentas));
        Assert.Equal(240m, reporte.PorHora.Sum(h => h.Ingresos));
        Assert.True(reporte.PorHora.Count >= 13);      // al menos de 7:00 a 19:00
    }
}
