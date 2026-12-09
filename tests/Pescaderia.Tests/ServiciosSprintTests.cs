using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>Casos de uso del Sprint 1 con repositorios en memoria.</summary>
public class ServiciosSprintTests
{
    private sealed class Memoria : IProductoRepositorio, IUsuarioRepositorio, ISuplidorRepositorio,
        ILoteRepositorio, IVentaRepositorio, IUnitOfWork
    {
        public List<Producto> Productos { get; } = new();
        public List<Usuario> Usuarios { get; } = new();
        public List<Suplidor> Suplidores { get; } = new();
        public List<Lote> Lotes { get; } = new();
        public List<Venta> Ventas { get; } = new();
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

        // Usuario
        public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
            => Task.FromResult(Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario));
        public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Usuarios.FirstOrDefault(u => u.Id == id));
        public Task<IReadOnlyList<Usuario>> ListarUsuariosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Usuario>>(Usuarios.ToList());
        public Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
        {
            Usuarios.Add(usuario);
            return Task.CompletedTask;
        }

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
            => Task.FromResult<IReadOnlyList<EntradaDto>>(Lotes
                .Select(l => new EntradaDto(l.Id, l.Codigo, "p", "s", l.PesoInicialLb, l.CostoPorLibra, l.FechaEntradaUtc))
                .Take(cantidad).ToList());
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
        public void Actualizar(Venta venta) { }
        public Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Venta>>(Ventas.ToList());

        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    private sealed class HasherFalso : IPasswordHasher
    {
        public string Hash(string password) => "hash:" + password;
        public bool Verificar(string hashAlmacenado, string password) => hashAlmacenado == "hash:" + password;
    }

    // ---------- HU-10: autenticación y roles ----------
    [Fact]
    public async Task Auth_CredencialesCorrectas_DevuelveUsuarioConRol()
    {
        var m = new Memoria();
        var auth = new AuthService(m, new HasherFalso(), m);
        await auth.CrearUsuarioAsync("Cajero1", "Ana Pérez", "Clave1234", "Cajero");

        var dto = await auth.AutenticarAsync(" cajero1 ", "Clave1234");

        Assert.NotNull(dto);
        Assert.Equal(Roles.Cajero, dto!.Rol);
        Assert.Equal("Ana Pérez", dto.NombreCompleto);
    }

    [Theory]
    [InlineData("cajero1", "otra")]
    [InlineData("noexiste", "Clave1234")]
    [InlineData("", "Clave1234")]
    [InlineData("cajero1", "")]
    public async Task Auth_CredencialesIncorrectas_DevuelveNull(string usuario, string password)
    {
        var m = new Memoria();
        var auth = new AuthService(m, new HasherFalso(), m);
        await auth.CrearUsuarioAsync("cajero1", "Ana Pérez", "Clave1234", "Cajero");

        Assert.Null(await auth.AutenticarAsync(usuario, password));
    }

    [Fact]
    public async Task Auth_UsuarioDesactivado_NoEntra()
    {
        var m = new Memoria();
        var auth = new AuthService(m, new HasherFalso(), m);
        await auth.CrearUsuarioAsync("cajero1", "Ana", "Clave1234", "Cajero");
        m.Usuarios[0].Desactivar();

        Assert.Null(await auth.AutenticarAsync("cajero1", "Clave1234"));
    }

    [Fact]
    public async Task Auth_CrearUsuario_ValidaClaveRolYDuplicado()
    {
        var m = new Memoria();
        var auth = new AuthService(m, new HasherFalso(), m);

        await Assert.ThrowsAsync<DomainException>(() => auth.CrearUsuarioAsync("a", "A", "corta", "Cajero"));
        await Assert.ThrowsAsync<DomainException>(() => auth.CrearUsuarioAsync("a", "A", "Clave1234", "Gerente"));
        await auth.CrearUsuarioAsync("a", "A", "Clave1234", "Administrador");
        await Assert.ThrowsAsync<DomainException>(() => auth.CrearUsuarioAsync("A", "A", "Clave1234", "Cajero"));
    }

    // ---------- HU-03: precios ----------
    [Fact]
    public async Task Productos_ActualizarPrecios_AplicaNuevoPrecioFijoALasVentasSiguientes()
    {
        var m = new Memoria();
        var productos = new ProductoService(m, m);
        var ventas = new VentaService(m, m, m, m);
        var creado = await productos.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m); // 140.00
        await ((ILoteRepositorio)m).AgregarAsync(new Lote(creado.Id, "L-A", 100m, DateTime.UtcNow.AddDays(-1))); // una venta exige inventario
        
        var antes = await ventas.RegistrarAsync(1, "Cajero", new[] { new LineaVentaSolicitud(creado.Id, 1m) });
        var dto = await productos.ActualizarPreciosAsync(creado.Id, 120m, 50m);          // 180.00
        var despues = await ventas.RegistrarAsync(1, "Cajero", new[] { new LineaVentaSolicitud(creado.Id, 1m) });

        Assert.Equal(140m, antes.Total);
        Assert.Equal(180m, dto.PrecioPorLibra);
        Assert.Equal(180m, despues.Total);
    }

    [Fact]
    public async Task Productos_ActualizarPrecios_ProductoInexistente_LanzaKeyNotFound()
    {
        var m = new Memoria();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => new ProductoService(m, m).ActualizarPreciosAsync(99, 10m, 10m));
    }

    // ---------- HU-14: suplidores ----------
    [Fact]
    public async Task Suplidores_Crear_GuardaYListar()
    {
        var m = new Memoria();
        var service = new SuplidorService(m, m);

        var dto = await service.CrearAsync("Pescados del Sur", "809-555-0101", null, null);

        Assert.Equal("Pescados del Sur", dto.Nombre);
        Assert.Single(await service.ListarAsync());
        Assert.Equal(1, m.Guardados);
    }

    [Fact]
    public async Task Suplidores_NombreDuplicado_Falla()
    {
        var m = new Memoria();
        var service = new SuplidorService(m, m);
        await service.CrearAsync("Pescados del Sur", null, null, null);

        await Assert.ThrowsAsync<DomainException>(() => service.CrearAsync(" Pescados del Sur ", null, null, null));
    }

    // ---------- HU-01: entrada de mercancía ----------
    private static async Task<(Memoria m, EntradaMercanciaService s, int productoId, int suplidorId)> PrepararEntrada()
    {
        var m = new Memoria();
        var producto = await new ProductoService(m, m).CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);
        var suplidor = await new SuplidorService(m, m).CrearAsync("Pescados del Sur", null, null, null);
        return (m, new EntradaMercanciaService(m, m, m, m), producto.Id, suplidor.Id);
    }

    [Fact]
    public async Task Entrada_Registrar_CreaLoteYActualizaInventario()
    {
        var (m, s, productoId, suplidorId) = await PrepararEntrada();

        var e1 = await s.RegistrarAsync(productoId, suplidorId, 40.5m, 110m);
        await s.RegistrarAsync(productoId, suplidorId, 10m, 112m);

        Assert.StartsWith("L", e1.CodigoLote);
        Assert.Equal(2, m.Lotes.Count);
        var existencia = Assert.Single(await s.ExistenciasAsync());
        Assert.Equal(50.5m, existencia.PesoDisponibleLb);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Entrada_PesoInvalido_NoRegistra(double peso)
    {
        var (m, s, productoId, suplidorId) = await PrepararEntrada();

        await Assert.ThrowsAsync<DomainException>(() => s.RegistrarAsync(productoId, suplidorId, (decimal)peso, 110m));
        Assert.Empty(m.Lotes);
    }

    [Fact]
    public async Task Entrada_ProductoOSuplidorInexistente_LanzaKeyNotFound()
    {
        var (_, s, productoId, suplidorId) = await PrepararEntrada();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => s.RegistrarAsync(99, suplidorId, 5m, 100m));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => s.RegistrarAsync(productoId, 99, 5m, 100m));
    }

    // ---------- HU-02 / HU-08: venta y ticket ----------
    [Fact]
    public async Task Venta_Registrar_CalculaTotalYGeneraTicket()
    {
        var m = new Memoria();
        var pargo = await new ProductoService(m, m).CrearConCostoAsync("Pargo", "Pescado", 100m, 20m);   // 120.00
        await ((ILoteRepositorio)m).AgregarAsync(new Lote(pargo.Id, "L-B", 100m, DateTime.UtcNow.AddDays(-1))); // una venta exige inventario
        var ventas = new VentaService(m, m, m, m);

        var ticket = await ventas.RegistrarAsync(5, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 3.5m) });

        Assert.Equal(420m, ticket.Total);
        Assert.Equal("T-000001", ticket.Numero);
        var linea = Assert.Single(ticket.Lineas);
        Assert.Equal(3.5m, linea.PesoLb);
        Assert.Equal(120m, linea.PrecioPorLibra);
        Assert.Equal(420m, linea.Subtotal);
        Assert.Equal("Ana", ticket.Cajero);
    }

    [Fact]
    public async Task Venta_SinLineas_Falla()
    {
        var m = new Memoria();
        await Assert.ThrowsAsync<DomainException>(() => new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", Array.Empty<LineaVentaSolicitud>()));
    }

    [Fact]
    public async Task Venta_PesoCero_NoSeRegistra()
    {
        var m = new Memoria();
        var pargo = await new ProductoService(m, m).CrearConCostoAsync("Pargo", "Pescado", 100m, 20m);

        await Assert.ThrowsAsync<DomainException>(() =>
            new VentaService(m, m, m, m).RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 0m) }));
        Assert.Empty(m.Ventas);
    }

    [Fact]
    public async Task Venta_ObtenerTicket_DevuelveElDetalleGuardado()
    {
        var m = new Memoria();
        var pargo = await new ProductoService(m, m).CrearConCostoAsync("Pargo", "Pescado", 100m, 20m);
        await ((ILoteRepositorio)m).AgregarAsync(new Lote(pargo.Id, "L-C", 100m, DateTime.UtcNow.AddDays(-1))); // una venta exige inventario
        var ventas = new VentaService(m, m, m, m);
        var creado = await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 2m) });

        var ticket = await ventas.ObtenerTicketAsync(creado.Id);

        Assert.NotNull(ticket);
        Assert.Equal(240m, ticket!.Total);
        Assert.Null(await ventas.ObtenerTicketAsync(999));
    }

    // ---------- HU-05: cierre de caja ----------
    [Fact]
    public async Task CierreCaja_TotalizaIngresosPorCajeroYProducto()
    {
        var m = new Memoria();
        var productos = new ProductoService(m, m);
        var pargo = await productos.CrearConCostoAsync("Pargo", "Pescado", 100m, 20m);      // 120
        var camaron = await productos.CrearConCostoAsync("Camarón", "Mariscos", 200m, 50m); // 300
        await ((ILoteRepositorio)m).AgregarAsync(new Lote(pargo.Id, "L-D1", 100m, DateTime.UtcNow.AddDays(-1))); // una venta exige inventario
        await ((ILoteRepositorio)m).AgregarAsync(new Lote(camaron.Id, "L-D2", 100m, DateTime.UtcNow.AddDays(-1))); // una venta exige inventario
        var ventas = new VentaService(m, m, m, m);
        await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 2m) });                    // 240
        await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(camaron.Id, 1m), new LineaVentaSolicitud(pargo.Id, 1m) }); // 420
        await ventas.RegistrarAsync(2, "Luis", new[] { new LineaVentaSolicitud(pargo.Id, 5m) });                   // 600

        var cierre = await new CierreCajaService(m).GenerarAsync(DateOnly.FromDateTime(DateTime.Now));

        Assert.Equal(3, cierre.CantidadVentas);
        Assert.Equal(1260m, cierre.TotalIngresos);
        Assert.Equal(9m, cierre.TotalLibras);
        Assert.Equal(2, cierre.PorCajero.Count);
        Assert.Equal(660m, cierre.PorCajero.Single(c => c.Cajero == "Ana").Total);
        Assert.Equal(8m, cierre.PorProducto.Single(p => p.Producto == "Pargo").Libras);
    }

    [Fact]
    public async Task CierreCaja_SinVentas_DevuelveCeros()
    {
        var cierre = await new CierreCajaService(new Memoria()).GenerarAsync(new DateOnly(2026, 1, 1));

        Assert.Equal(0, cierre.CantidadVentas);
        Assert.Equal(0m, cierre.TotalIngresos);
        Assert.Empty(cierre.PorProducto);
    }
}
