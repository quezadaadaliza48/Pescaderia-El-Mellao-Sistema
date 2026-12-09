using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Reservas;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>
/// Lote 4: ventas físicas y por delivery (solo el delivery se devuelve), ventas sin importes negativos,
/// reservas (HU-21), cancelación de reservas (HU-22) y eliminación de suplidores.
/// </summary>
public class Lote4Tests
{
    // ------------------------------------------------------------ repositorio en memoria
    private sealed class Memoria : IProductoRepositorio, IVentaRepositorio, ISuplidorRepositorio, ILoteRepositorio,
        IReservaRepositorio, IUnitOfWork
    {
        public List<Producto> Productos { get; } = new();
        public List<Venta> Ventas { get; } = new();
        public List<Suplidor> Suplidores { get; } = new();
        public List<Lote> Lotes { get; } = new();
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
        Task<Venta?> IVentaRepositorio.ObtenerAsync(int id, CancellationToken ct)
            => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Venta>>(Ventas.ToList());
        public void Actualizar(Venta venta) { }

        // Suplidor
        Task<IReadOnlyList<Suplidor>> ISuplidorRepositorio.ListarAsync(CancellationToken ct)
            => Task.FromResult<IReadOnlyList<Suplidor>>(Suplidores.ToList());
        Task<Suplidor?> ISuplidorRepositorio.ObtenerAsync(int id, CancellationToken ct)
            => Task.FromResult(Suplidores.FirstOrDefault(s => s.Id == id));
        public Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default)
            => Task.FromResult(Suplidores.Any(s => s.Nombre == nombre));
        public Task<bool> TieneLotesAsync(int suplidorId, CancellationToken ct = default)
            => Task.FromResult(Lotes.Any(l => l.SuplidorId == suplidorId));
        public Task AgregarAsync(Suplidor suplidor, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(suplidor, Suplidores.Count + 1);
            Suplidores.Add(suplidor);
            return Task.CompletedTask;
        }
        public void Actualizar(Suplidor suplidor) { }
        public void Eliminar(Suplidor suplidor) => Suplidores.Remove(suplidor);

        // Lote
        public Task AgregarAsync(Lote lote, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(lote, Lotes.Count + 1);
            Lotes.Add(lote);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<EntradaDto>> ListarEntradasRecientesAsync(int cantidad, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EntradaDto>>(new List<EntradaDto>());
        public Task<IReadOnlyList<ExistenciaDto>> ListarExistenciasAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ExistenciaDto>>(Lotes
                .GroupBy(l => l.ProductoId)
                .Select(g => new ExistenciaDto(g.Key, "p", g.Sum(l => l.PesoDisponibleLb))).ToList());

        // Lote: CRUD, salida FIFO y salidas por venta (HU-19)
        public List<SalidaLote> Salidas { get; } = new();
        Task<Lote?> ILoteRepositorio.ObtenerAsync(int id, CancellationToken ct)
            => Task.FromResult(Lotes.FirstOrDefault(l => l.Id == id));
        public void Actualizar(Lote lote) { }
        public void Eliminar(Lote lote) => Lotes.Remove(lote);
        public Task<IReadOnlyList<Lote>> ListarDisponiblesFifoAsync(int productoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Lote>>(Lotes
                .Where(l => l.ProductoId == productoId && l.PesoDisponibleLb > 0)
                .OrderBy(l => l.FechaEntradaUtc).ThenBy(l => l.Id).ToList());
        public Task AgregarSalidaAsync(SalidaLote salida, CancellationToken ct = default)
        {
            Salidas.Add(salida);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<SalidaLote>> ListarSalidasDeVentaAsync(int ventaId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<SalidaLote>>(Salidas.Where(s => s.Venta is { Id: var id } && id == ventaId).ToList());

        // Reserva
        public Task AgregarAsync(Reserva reserva, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(reserva, Reservas.Count + 1);
            Reservas.Add(reserva);
            return Task.CompletedTask;
        }
        Task<Reserva?> IReservaRepositorio.ObtenerAsync(int id, CancellationToken ct)
            => Task.FromResult(Reservas.FirstOrDefault(r => r.Id == id));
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

    private static async Task<(Memoria Repo, int ProductoId)> ConProductoAsync()
    {
        var m = new Memoria();
        var pargo = await new ProductoService(m, m).CrearConCostoAsync("Pargo", "Pescado", 100m, 20m); // 120.00
        return (m, pargo.Id);
    }

    /// <summary>Una venta solo se acepta si hay existencia suficiente: este helper carga mercancía en un lote.</summary>
    private static Task ConStockAsync(Memoria m, int productoId, decimal libras = 100m)
        => ((ILoteRepositorio)m).AgregarAsync(new Lote(productoId, $"L-STOCK-{m.Lotes.Count + 1}", libras, DateTime.UtcNow.AddDays(-1)));

    // ------------------------------------------------------------ ventas sin importes negativos
    [Theory]
    [InlineData(-1)]
    [InlineData(-0.5)]
    [InlineData(0)]
    public void Venta_PesoNegativoOEnCero_SeRechaza(double peso)
    {
        var pargo = DominioSprintTests.ConId(new Producto("Pargo", "Pescado", 120m), 1);
        var venta = new Venta(1, "Ana", DateTime.UtcNow);

        Assert.Throws<DomainException>(() => venta.AgregarLinea(pargo, (decimal)peso));
        Assert.Empty(venta.Detalles);
        Assert.Equal(0m, venta.Total);
    }

    [Fact]
    public void Venta_PesoTanPequenoQueElSubtotalRedondeaACero_SeRechaza()
    {
        var barato = DominioSprintTests.ConId(new Producto("Sardina", "Pescado", 0.01m), 1);
        var venta = new Venta(1, "Ana", DateTime.UtcNow);

        Assert.Throws<DomainException>(() => venta.AgregarLinea(barato, 0.001m));
        Assert.Empty(venta.Detalles);
    }

    [Theory]
    [InlineData(-3)]
    [InlineData(0)]
    public async Task VentaService_PesoNegativoOEnCero_NoRegistraNada(double peso)
    {
        var (m, productoId) = await ConProductoAsync();
        await ConStockAsync(m, productoId);
        var ventas = new VentaService(m, m, m, m);

        await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, (decimal)peso) }));
        // Una línea mala invalida toda la venta aunque otra línea sea correcta.
        await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 1m), new LineaVentaSolicitud(productoId, (decimal)peso) }));

        Assert.Empty(m.Ventas);
    }

    // ------------------------------------------------------------ física vs delivery
    [Fact]
    public async Task VentaService_PorDefectoEsFisicaYSinDireccion()
    {
        var (m, productoId) = await ConProductoAsync();
        await ConStockAsync(m, productoId);

        var ticket = await new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 2m) });

        Assert.Equal(TipoVenta.Fisica, ticket.Tipo);
        Assert.Null(ticket.DireccionEntrega);
        Assert.False(ticket.PuedeDevolverse);
        Assert.Equal("Compra física", ticket.TipoTexto);
    }

    [Fact]
    public async Task VentaService_Delivery_GuardaTipoYDireccionEnElTicket()
    {
        var (m, productoId) = await ConProductoAsync();
        await ConStockAsync(m, productoId);
        var ventas = new VentaService(m, m, m, m);

        var creado = await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 2m) },
            TipoVenta.Delivery, "  Calle 1 #5, Naco ");
        var ticket = await ventas.ObtenerTicketAsync(creado.Id);

        Assert.NotNull(ticket);
        Assert.True(ticket!.EsDelivery);
        Assert.True(ticket.PuedeDevolverse);
        Assert.Equal("Calle 1 #5, Naco", ticket.DireccionEntrega);
        Assert.Equal(240m, ticket.Total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Venta_Delivery_SinDireccion_Falla(string? direccion)
        => Assert.Throws<DomainException>(() => new Venta(1, "Ana", DateTime.UtcNow, TipoVenta.Delivery, direccion));

    [Fact]
    public void Venta_Fisica_IgnoraLaDireccion()
    {
        var venta = new Venta(1, "Ana", DateTime.UtcNow, TipoVenta.Fisica, "Calle 1");
        Assert.Null(venta.DireccionEntrega);
    }

    // ------------------------------------------------------------ devoluciones: solo delivery
    [Fact]
    public void Venta_Fisica_NoTieneDevolucion()
    {
        var venta = new Venta(1, "Ana", DateTime.UtcNow);

        var ex = Assert.Throws<DomainException>(() => venta.Devolver("Cambió de opinión", DateTime.UtcNow));

        Assert.Contains("físicas", ex.Message);
        Assert.Equal(EstadoVenta.Completada, venta.Estado);
        Assert.False(venta.PuedeDevolverse);
    }

    [Fact]
    public void Venta_Delivery_SeDevuelveUnaVezYConMotivo()
    {
        var venta = new Venta(1, "Ana", DateTime.UtcNow, TipoVenta.Delivery, "Calle 1");
        var ahora = DateTime.UtcNow;

        Assert.Throws<DomainException>(() => venta.Devolver("  ", ahora));
        Assert.Equal(EstadoVenta.Completada, venta.Estado);

        venta.Devolver("  Producto en mal estado ", ahora);

        Assert.Equal(EstadoVenta.Devuelta, venta.Estado);
        Assert.Equal("Producto en mal estado", venta.MotivoDevolucion);
        Assert.Equal(ahora, venta.DevueltaUtc);
        Assert.False(venta.PuedeDevolverse);
        Assert.Throws<DomainException>(() => venta.Devolver("Otra vez", ahora));
    }

    [Fact]
    public async Task VentaService_Devolver_Fisica_Falla()
    {
        var (m, productoId) = await ConProductoAsync();
        await ConStockAsync(m, productoId);
        var ventas = new VentaService(m, m, m, m);
        var creado = await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 1m) });

        await Assert.ThrowsAsync<DomainException>(() => ventas.DevolverAsync(creado.Id, "Motivo"));

        Assert.Equal(EstadoVenta.Completada, m.Ventas[0].Estado);
    }

    [Fact]
    public async Task VentaService_Devolver_VentaInexistente_LanzaKeyNotFound()
    {
        var m = new Memoria();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => new VentaService(m, m, m, m).DevolverAsync(99, "Motivo"));
    }

    [Fact]
    public async Task VentaService_Devolver_Delivery_QuedaDevueltaYNoCuentaComoIngreso()
    {
        var (m, productoId) = await ConProductoAsync();
        await ConStockAsync(m, productoId);
        var ventas = new VentaService(m, m, m, m);
        await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 1m) });                          // física: 120
        var delivery = await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(productoId, 2m) },
            TipoVenta.Delivery, "Calle 1");                                                                                // delivery: 240

        var devuelto = await ventas.DevolverAsync(delivery.Id, "No era lo pedido");

        Assert.True(devuelto.EstaDevuelta);
        Assert.Equal("No era lo pedido", devuelto.MotivoDevolucion);
        var cierre = await new CierreCajaService(m).GenerarAsync(DateOnly.FromDateTime(DateTime.Now));
        Assert.Equal(1, cierre.CantidadVentas);
        Assert.Equal(120m, cierre.TotalIngresos);
        Assert.Single(await ventas.VentasDelDiaAsync(DateOnly.FromDateTime(DateTime.Now)));
        // El registro se conserva: el ticket de la venta devuelta sigue existiendo.
        Assert.NotNull(await ventas.ObtenerTicketAsync(delivery.Id));
    }

    /// <summary>Mañana a las 10:00 a. m. (hora local, dentro del horario de reservas) expresada en UTC.</summary>
    private static DateTime Retiro()
    {
        var local = DateTime.Today.AddDays(1).AddHours(10);
        return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), TimeZoneInfo.Local);
    }

    // ------------------------------------------------------------ HU-21 reservas
    private static async Task<(Memoria Repo, ReservaService Servicio, int ProductoId)> ConInventarioAsync(decimal libras)
    {
        var (m, productoId) = await ConProductoAsync();
        var suplidor = await new SuplidorService(m, m).CrearAsync("Pescados del Sur", null, null, null);
        await new EntradaMercanciaService(m, m, m, m).RegistrarAsync(productoId, suplidor.Id, libras, 100m);
        return (m, new ReservaService(m, m, m, m), productoId);
    }

    [Fact]
    public async Task Reserva_ConInventarioSuficiente_QuedaActivaYDescuentaLoDisponible()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);

        var dto = await servicio.CrearAsync(1, "Ana", productoId, "  María  ", "8095550101", 4m, Retiro());
        var disp = await servicio.DisponibilidadAsync(productoId);

        Assert.Equal("R-000001", dto.Numero);
        Assert.Equal("María", dto.Cliente);
        Assert.True(dto.EstaActiva);
        Assert.Equal(10m, disp.ExistenciaLb);
        Assert.Equal(4m, disp.ReservadoLb);
        Assert.Equal(6m, disp.DisponibleLb);
        Assert.Single(m.Reservas);
    }

    [Fact]
    public async Task Reserva_MasDeLoDisponible_Falla()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);
        await servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 8m, Retiro());

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            servicio.CrearAsync(1, "Ana", productoId, "Luis", "8095550101", 3m, Retiro()));

        Assert.Contains("Disponible para reservar", ex.Message);
        Assert.Single(m.Reservas);
    }

    [Fact]
    public async Task Reserva_SinInventario_Falla()
    {
        var (m, productoId) = await ConProductoAsync();
        var servicio = new ReservaService(m, m, m, m);

        await Assert.ThrowsAsync<DomainException>(() =>
            servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 1m, Retiro()));
        Assert.Empty(m.Reservas);
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(0)]
    public async Task Reserva_PesoNegativoOEnCero_Falla(double peso)
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);

        await Assert.ThrowsAsync<DomainException>(() =>
            servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", (decimal)peso, Retiro()));
        Assert.Empty(m.Reservas);
    }

    [Fact]
    public async Task Reserva_FechaDeRetiroPasada_Falla()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);

        await Assert.ThrowsAsync<DomainException>(() =>
            servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 1m, DateTime.UtcNow.AddMinutes(-5)));
        Assert.Empty(m.Reservas);
    }

    [Fact]
    public async Task Reserva_ClienteVacioProductoInactivoOInexistente_Falla()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);
        var manana = Retiro();

        await Assert.ThrowsAsync<DomainException>(() => servicio.CrearAsync(1, "Ana", productoId, "  ", "8095550101", 1m, manana));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.CrearAsync(1, "Ana", 99, "María", "8095550101", 1m, manana));

        await new ProductoService(m, m).CambiarEstadoAsync(productoId, false);
        await Assert.ThrowsAsync<DomainException>(() => servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 1m, manana));
        Assert.Empty(m.Reservas);
    }

    // ------------------------------------------------------------ HU-22 cancelación de reservas
    [Fact]
    public async Task Reserva_Cancelar_ConMotivo_LiberaElPesoYConservaElRegistro()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);
        var reserva = await servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 6m, Retiro());

        var cancelada = await servicio.CancelarAsync(reserva.Id, "  El cliente ya no la necesita ");
        var disp = await servicio.DisponibilidadAsync(productoId);

        Assert.Equal(EstadoReserva.Cancelada, cancelada.Estado);
        Assert.Equal("El cliente ya no la necesita", cancelada.MotivoCancelacion);
        Assert.NotNull(cancelada.CanceladaUtc);
        Assert.Equal(0m, disp.ReservadoLb);
        Assert.Equal(10m, disp.DisponibleLb);
        Assert.Single(m.Reservas);                                               // el registro se conserva
        Assert.Empty(await servicio.ListarAsync(EstadoReserva.Activa));
        Assert.Single(await servicio.ListarAsync(EstadoReserva.Cancelada));
        // Lo liberado se puede volver a reservar.
        await servicio.CrearAsync(1, "Ana", productoId, "Luis", "8095550101", 10m, Retiro());
    }

    [Fact]
    public async Task Reserva_Cancelar_SinMotivo_Falla_YSigueActiva()
    {
        var (m, servicio, productoId) = await ConInventarioAsync(10m);
        var reserva = await servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 6m, Retiro());

        await Assert.ThrowsAsync<DomainException>(() => servicio.CancelarAsync(reserva.Id, "   "));

        Assert.True(m.Reservas[0].EstaActiva);
        Assert.Equal(6m, (await servicio.DisponibilidadAsync(productoId)).ReservadoLb);
    }

    [Fact]
    public async Task Reserva_Cancelar_DosVecesOInexistente_Falla()
    {
        var (_, servicio, productoId) = await ConInventarioAsync(10m);
        var reserva = await servicio.CrearAsync(1, "Ana", productoId, "María", "8095550101", 6m, Retiro());
        await servicio.CancelarAsync(reserva.Id, "Motivo");

        await Assert.ThrowsAsync<DomainException>(() => servicio.CancelarAsync(reserva.Id, "Otra vez"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.CancelarAsync(99, "Motivo"));
    }

    [Fact]
    public void ReservaService_AUtc_RespetaUtcLocalYSinZona()
    {
        var utc = new DateTime(2026, 12, 1, 15, 0, 0, DateTimeKind.Utc);
        var sinZona = new DateTime(2026, 12, 1, 15, 0, 0, DateTimeKind.Unspecified);

        Assert.Equal(utc, ReservaService.AUtc(utc));
        Assert.Equal(DateTimeKind.Utc, ReservaService.AUtc(sinZona).Kind);
        Assert.Equal(TimeZoneInfo.ConvertTimeToUtc(sinZona, TimeZoneInfo.Local), ReservaService.AUtc(sinZona));
        Assert.Equal(DateTimeKind.Utc, ReservaService.AUtc(DateTime.Now).Kind);
    }

    // ------------------------------------------------------------ eliminar y actualizar suplidores
    [Fact]
    public async Task Suplidor_Eliminar_SinEntradas_LoQuitaDelPrograma()
    {
        var m = new Memoria();
        var servicio = new SuplidorService(m, m);
        var a = await servicio.CrearAsync("Pescados del Sur", null, null, null);
        await servicio.CrearAsync("Mariscos del Este", null, null, null);

        await servicio.EliminarAsync(a.Id);

        Assert.Equal("Mariscos del Este", Assert.Single(await servicio.ListarAsync()).Nombre);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ObtenerAsync(a.Id));
    }

    [Fact]
    public async Task Suplidor_Eliminar_ConEntradasDeMercancia_Falla_YSeConserva()
    {
        var (m, _, _) = await ConInventarioAsync(10m);
        var servicio = new SuplidorService(m, m);

        var ex = await Assert.ThrowsAsync<DomainException>(() => servicio.EliminarAsync(m.Suplidores[0].Id));

        Assert.Contains("Desactívelo", ex.Message);
        Assert.Single(m.Suplidores);
        // Alternativa permitida: desactivarlo, y deja de ofrecerse al registrar entradas.
        await servicio.CambiarEstadoAsync(m.Suplidores[0].Id, false);
        Assert.Empty(await servicio.ListarActivosAsync());
    }

    [Fact]
    public async Task Suplidor_Eliminar_Inexistente_LanzaKeyNotFound()
    {
        var m = new Memoria();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => new SuplidorService(m, m).EliminarAsync(99));
    }

    [Fact]
    public async Task Suplidor_Actualizar_CambiaLosDatosYRespetaElNombreUnico()
    {
        var m = new Memoria();
        var servicio = new SuplidorService(m, m);
        var a = await servicio.CrearAsync("Pescados del Sur", "8095550101", null, null);
        await servicio.CrearAsync("Mariscos del Este", null, null, null);

        var dto = await servicio.ActualizarAsync(a.Id, "Pescados del Sur SRL", "809-555-0202", "ventas@sur.do", "Av. Mella 10");

        Assert.Equal("Pescados del Sur SRL", dto.Nombre);
        Assert.Equal("809-555-0202", dto.Telefono);
        Assert.Equal("ventas@sur.do", dto.Correo);
        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(a.Id, "mariscos del este", null, null, null));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ActualizarAsync(99, "X", null, null, null));
    }

    // ------------------------------------------------------------ permisos nuevos
    [Fact]
    public void Permisos_Nuevos_EstanEnElCatalogoYSoloElAdministradorLosTieneTodos()
    {
        var nombres = Permisos.Catalogo.Select(c => c.Nombre).ToList();

        Assert.Contains(Permisos.VentasDevolver, nombres);
        Assert.Contains(Permisos.SuplidoresEliminar, nombres);
        Assert.Contains(Permisos.ReservasVer, nombres);
        Assert.Contains(Permisos.ReservasCrear, nombres);
        Assert.Contains(Permisos.ReservasCancelar, nombres);
        Assert.Equal(nombres, Permisos.PorDefecto(Rol.Administrador).ToList());
    }
}
