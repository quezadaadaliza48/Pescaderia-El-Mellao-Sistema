using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>Lote 2: bloqueo de cuenta, administración de usuarios, permisos por rol, estado activo y auditoría.</summary>
public class Lote2Tests
{
    // ------------------------------------------------------------ fakes
    private sealed class HasherFalso : IPasswordHasher
    {
        public string Hash(string password) => "hash:" + password;
        public bool Verificar(string hashAlmacenado, string password) => hashAlmacenado == "hash:" + password;
    }

    private sealed class UsuariosFalso : IUsuarioRepositorio, IUnitOfWork
    {
        public List<Usuario> Datos { get; } = new();
        public int Guardados { get; private set; }

        public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
            => Task.FromResult(Datos.FirstOrDefault(u => u.NombreUsuario == nombreUsuario));
        public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Datos.FirstOrDefault(u => u.Id == id));
        public Task<IReadOnlyList<Usuario>> ListarUsuariosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Usuario>>(Datos.ToList());
        public Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(usuario, Datos.Count + 1);
            Datos.Add(usuario);
            return Task.CompletedTask;
        }
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }

        public Usuario Agregar(string nombreUsuario, Rol rol)
        {
            var usuario = new Usuario(nombreUsuario, "Usuario " + nombreUsuario, "hash:Clave1234", rol);
            DominioSprintTests.ConId(usuario, Datos.Count + 1);
            Datos.Add(usuario);
            return usuario;
        }
    }

    private sealed class PermisosFalso : IPermisoRepositorio, IUnitOfWork
    {
        public List<Permiso> Todos { get; } = Permisos.Catalogo
            .Select(c => new Permiso(c.Nombre, c.Modulo, c.Descripcion))
            .ToList();
        public Dictionary<Rol, HashSet<string>> PorRol { get; } = new()
        {
            [Rol.Cajero] = new HashSet<string> { Permisos.VentasVer }
        };
        public int Guardados { get; private set; }

        public Task<IReadOnlyList<Permiso>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Permiso>>(Todos.ToList());
        public Task<IReadOnlyList<string>> NombresDeRolAsync(Rol rol, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<string>>(PorRol.TryGetValue(rol, out var set) ? set.ToList() : new List<string>());
        public Task ReemplazarPermisosDeRolAsync(Rol rol, IReadOnlyCollection<string> nombres, CancellationToken ct = default)
        {
            PorRol[rol] = nombres.ToHashSet();
            return Task.CompletedTask;
        }
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    private sealed class VentasFalso : IProductoRepositorio, IVentaRepositorio, ILoteRepositorio, IUnitOfWork
    {
        public List<Lote> Lotes { get; } = new();
        public List<SalidaLote> Salidas { get; } = new();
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

        public List<Producto> Productos { get; } = new();
        public List<Venta> Ventas { get; } = new();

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
        public void Actualizar(Venta venta) { }
        public Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task AgregarAsync(Venta venta, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(venta, Ventas.Count + 1);
            Ventas.Add(venta);
            return Task.CompletedTask;
        }
        Task<Venta?> IVentaRepositorio.ObtenerAsync(int id, CancellationToken ct)
            => Task.FromResult(Ventas.FirstOrDefault(v => v.Id == id));
        public Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Venta>>(Ventas.ToList());
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default) => Task.FromResult(1);
    }

    private sealed class AuditoriaFalso : IAuditoriaRepositorio, IUnitOfWork
    {
        public List<AuditLog> Datos { get; } = new();
        public Task AgregarAsync(AuditLog registro, CancellationToken ct = default)
        {
            Datos.Add(registro);
            return Task.CompletedTask;
        }
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default) => Task.FromResult(1);
    }

    private sealed class UsuarioFalso : IUsuarioActual
    {
        public int? Id => 5;
        public string Nombre => "Ana Pérez";
    }

    private static (AuthService servicio, UsuariosFalso repo) Auth()
    {
        var repo = new UsuariosFalso();
        repo.Datos.Add(DominioSprintTests.ConId(new Usuario("ana", "Ana Pérez", "hash:Clave1234", Rol.Cajero), 1));
        return (new AuthService(repo, new HasherFalso(), repo), repo);
    }

    private static (UsuarioAdminService servicio, UsuariosFalso repo) Admin()
    {
        var repo = new UsuariosFalso();
        return (new UsuarioAdminService(repo, new HasherFalso(), repo), repo);
    }

    // ------------------------------------------------------------ Usuario: bloqueo de cuenta
    [Fact]
    public void Usuario_SeBloqueaTrasCincoIntentosFallidos()
    {
        var u = new Usuario("ana", "Ana", "hash", Rol.Cajero);
        var ahora = new DateTime(2026, 11, 6, 12, 0, 0, DateTimeKind.Utc);

        for (var i = 0; i < 4; i++) u.RegistrarIntentoFallido(ahora);
        Assert.False(u.EstaBloqueado(ahora));
        Assert.Equal(4, u.IntentosFallidos);

        u.RegistrarIntentoFallido(ahora);

        Assert.True(u.EstaBloqueado(ahora));
        Assert.Equal(0, u.IntentosFallidos);
        Assert.Equal(15, u.MinutosDeBloqueoRestantes(ahora));
        Assert.False(u.EstaBloqueado(ahora.AddMinutes(16)));
    }

    [Fact]
    public void Usuario_UnBloqueoVencido_ReiniciaElConteo()
    {
        var u = new Usuario("ana", "Ana", "hash", Rol.Cajero);
        var ahora = new DateTime(2026, 11, 6, 12, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < 5; i++) u.RegistrarIntentoFallido(ahora);

        u.RegistrarIntentoFallido(ahora.AddMinutes(20));

        Assert.False(u.EstaBloqueado(ahora.AddMinutes(20)));
        Assert.Equal(1, u.IntentosFallidos);
        Assert.Null(u.BloqueadoHastaUtc);
    }

    [Fact]
    public void Usuario_AccesoExitoso_LimpiaLosIntentosSoloSiHabiaAlgo()
    {
        var u = new Usuario("ana", "Ana", "hash", Rol.Cajero);
        Assert.False(u.RegistrarAccesoExitoso());

        u.RegistrarIntentoFallido(DateTime.UtcNow);
        u.RegistrarIntentoFallido(DateTime.UtcNow);

        Assert.True(u.RegistrarAccesoExitoso());
        Assert.Equal(0, u.IntentosFallidos);
    }

    [Fact]
    public void Usuario_ActualizarActivarYCambiarPassword()
    {
        var u = new Usuario("ana", "Ana", "hash", Rol.Cajero);

        u.Actualizar("  Ana María ", Rol.Administrador);
        u.Desactivar();
        u.Activar();
        u.CambiarPasswordHash("otro");

        Assert.Equal("Ana María", u.NombreCompleto);
        Assert.Equal(Rol.Administrador, u.Rol);
        Assert.True(u.Activo);
        Assert.Equal("otro", u.PasswordHash);
        Assert.Throws<DomainException>(() => u.Actualizar(" ", Rol.Cajero));
        Assert.Throws<DomainException>(() => u.CambiarPasswordHash(""));
    }

    // ------------------------------------------------------------ AuthService: bloqueo
    [Fact]
    public async Task Auth_CincoFallos_BloqueanLaCuentaYAvisan()
    {
        var (servicio, repo) = Auth();

        for (var i = 0; i < 4; i++) Assert.Null(await servicio.AutenticarAsync("ana", "incorrecta"));
        var ex = await Assert.ThrowsAsync<DomainException>(() => servicio.AutenticarAsync("ana", "incorrecta"));

        Assert.Contains("bloqueada", ex.Message);
        Assert.True(repo.Datos[0].EstaBloqueado(DateTime.UtcNow));
    }

    [Fact]
    public async Task Auth_CuentaBloqueada_RechazaIncluSoLaContrasenaCorrecta()
    {
        var (servicio, _) = Auth();
        for (var i = 0; i < 4; i++) await servicio.AutenticarAsync("ana", "incorrecta");
        await Assert.ThrowsAsync<DomainException>(() => servicio.AutenticarAsync("ana", "incorrecta"));

        await Assert.ThrowsAsync<DomainException>(() => servicio.AutenticarAsync("ana", "Clave1234"));
    }

    [Fact]
    public async Task Auth_AccesoCorrecto_ReiniciaLosIntentosFallidos()
    {
        var (servicio, repo) = Auth();
        await servicio.AutenticarAsync("ana", "incorrecta");
        await servicio.AutenticarAsync("ana", "incorrecta");
        Assert.Equal(2, repo.Datos[0].IntentosFallidos);

        var dto = await servicio.AutenticarAsync("ana", "Clave1234");

        Assert.NotNull(dto);
        Assert.Equal(0, repo.Datos[0].IntentosFallidos);
    }

    // ------------------------------------------------------------ UsuarioAdminService
    [Fact]
    public async Task Admin_NoPuedeDesactivarSuPropiaCuenta()
    {
        var (servicio, repo) = Admin();
        repo.Agregar("admin1", Rol.Administrador);
        repo.Agregar("admin2", Rol.Administrador);

        await Assert.ThrowsAsync<DomainException>(() => servicio.CambiarEstadoAsync(1, false, usuarioActualId: 1));
    }

    [Fact]
    public async Task Admin_DebeQuedarAlMenosUnAdministradorActivo()
    {
        var (servicio, repo) = Admin();
        repo.Agregar("admin", Rol.Administrador);
        repo.Agregar("cajero", Rol.Cajero);

        await Assert.ThrowsAsync<DomainException>(() => servicio.CambiarEstadoAsync(1, false, usuarioActualId: 2));
        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(1, "Admin", "Cajero"));
        Assert.True(repo.Datos[0].Activo);
        Assert.Equal(Rol.Administrador, repo.Datos[0].Rol);
    }

    [Fact]
    public async Task Admin_ConOtroAdministradorActivo_SiPuedeDesactivarOCambiarDeRol()
    {
        var (servicio, repo) = Admin();
        repo.Agregar("admin1", Rol.Administrador);
        repo.Agregar("admin2", Rol.Administrador);

        await servicio.CambiarEstadoAsync(1, false, usuarioActualId: 2);
        Assert.False(repo.Datos[0].Activo);

        await servicio.CambiarEstadoAsync(1, true, usuarioActualId: 2);
        var dto = await servicio.ActualizarAsync(1, "Ana", "Cajero");
        Assert.Equal("Cajero", dto.Rol);
    }

    [Fact]
    public async Task Admin_RestablecerPassword_ValidaLaLongitudYDesbloquea()
    {
        var (servicio, repo) = Admin();
        var u = repo.Agregar("ana", Rol.Cajero);
        for (var i = 0; i < 5; i++) u.RegistrarIntentoFallido(DateTime.UtcNow);
        Assert.True(u.EstaBloqueado(DateTime.UtcNow));

        await Assert.ThrowsAsync<DomainException>(() => servicio.RestablecerPasswordAsync(1, "corta"));
        await servicio.RestablecerPasswordAsync(1, "NuevaClave123");

        Assert.Equal("hash:NuevaClave123", u.PasswordHash);
        Assert.False(u.EstaBloqueado(DateTime.UtcNow));
    }

    [Fact]
    public async Task Admin_ActualizarConRolInvalidoOUsuarioInexistente_Falla()
    {
        var (servicio, repo) = Admin();
        repo.Agregar("ana", Rol.Cajero);

        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(1, "Ana", "Supervisor"));
        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(1, "Ana", "99"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ActualizarAsync(77, "Ana", "Cajero"));
    }

    // ------------------------------------------------------------ Permisos Modulo.Accion
    [Fact]
    public void Permisos_Catalogo_UsaFormatoModuloAccionSinDuplicados()
    {
        Assert.NotEmpty(Permisos.Catalogo);
        Assert.All(Permisos.Catalogo, c =>
        {
            Assert.Matches(@"^[A-Za-z]+\.[A-Za-z]+$", c.Nombre);
            Assert.False(string.IsNullOrWhiteSpace(c.Modulo));
            Assert.False(string.IsNullOrWhiteSpace(c.Descripcion));
        });
        Assert.Equal(Permisos.Catalogo.Count, Permisos.Catalogo.Select(c => c.Nombre).Distinct().Count());
    }

    [Fact]
    public void Permisos_PorDefecto_AdministradorTieneTodosYCajeroSoloVentasReservasEInventario()
    {
        var todos = Permisos.Catalogo.Select(c => c.Nombre).ToList();

        Assert.Equal(todos, Permisos.PorDefecto(Rol.Administrador).ToList());
        Assert.Equal(new List<string>
        {
            Permisos.InventarioVer, Permisos.VentasVer, Permisos.VentasCrear,
            Permisos.ReservasVer, Permisos.ReservasCrear, Permisos.ReservasCancelar
        }, Permisos.PorDefecto(Rol.Cajero).ToList());
        // Devolver ventas y eliminar suplidores son decisiones del administrador.
        Assert.DoesNotContain(Permisos.VentasDevolver, Permisos.PorDefecto(Rol.Cajero));
        Assert.DoesNotContain(Permisos.SuplidoresEliminar, Permisos.PorDefecto(Rol.Cajero));
        Assert.All(Permisos.PorDefecto(Rol.Cajero), n => Assert.Contains(n, todos));
    }

    [Fact]
    public async Task PermisoService_NoPermiteRestringirAlAdministrador()
    {
        var repo = new PermisosFalso();

        await Assert.ThrowsAsync<DomainException>(() =>
            new PermisoService(repo, repo).GuardarPermisosDeRolAsync(Rol.Administrador, new[] { Permisos.VentasVer }));
        Assert.Equal(0, repo.Guardados);
    }

    [Fact]
    public async Task PermisoService_IgnoraNombresDesconocidosYReportaLosCambios()
    {
        var repo = new PermisosFalso();             // el Cajero parte con Ventas.Ver
        var servicio = new PermisoService(repo, repo);

        var (agregados, quitados) = await servicio.GuardarPermisosDeRolAsync(Rol.Cajero,
            new[] { Permisos.VentasCrear, "Inventado.Total", "ventas.ver" });

        Assert.Equal(new List<string> { Permisos.VentasCrear }, agregados.ToList());
        Assert.Empty(quitados);
        Assert.Equal(new HashSet<string> { Permisos.VentasVer, Permisos.VentasCrear }, repo.PorRol[Rol.Cajero]);
        Assert.Equal(1, repo.Guardados);
    }

    [Fact]
    public async Task PermisoService_QuitarPermisos_LosReportaYConsultaPorRol()
    {
        var repo = new PermisosFalso();
        var servicio = new PermisoService(repo, repo);

        var (agregados, quitados) = await servicio.GuardarPermisosDeRolAsync(Rol.Cajero, Array.Empty<string>());

        Assert.Empty(agregados);
        Assert.Equal(new List<string> { Permisos.VentasVer }, quitados.ToList());
        Assert.False(await servicio.RolTienePermisoAsync(Rol.Cajero, Permisos.VentasVer));
        Assert.Empty(await servicio.PermisosDeRolAsync(Rol.Cajero));
    }

    // ------------------------------------------------------------ Estado activo / inactivo
    [Fact]
    public void ProductoYSuplidor_SeDesactivanYActivan()
    {
        var p = new Producto("Pargo", "Pescado", 140m);
        var s = new Suplidor("Pescados del Sur", null, null, null);
        Assert.True(p.Activo);
        Assert.True(s.Activo);

        p.Desactivar();
        s.Desactivar();
        Assert.False(p.Activo);
        Assert.False(s.Activo);

        p.Activar();
        s.Activar();
        Assert.True(p.Activo);
        Assert.True(s.Activo);
    }

    [Fact]
    public async Task ProductoService_CambiarEstadoYListarActivos()
    {
        var m = new VentasFalso();
        var servicio = new ProductoService(m, m);
        var pargo = await servicio.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);
        await servicio.CrearConCostoAsync("Mero", "Pescado", 150m, 40m);

        var dto = await servicio.CambiarEstadoAsync(pargo.Id, false);

        Assert.False(dto.Activo);
        Assert.Equal("Mero", Assert.Single(await servicio.ListarActivosAsync()).Nombre);
        Assert.Equal(2, (await servicio.ListarAsync()).Count);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.CambiarEstadoAsync(99, true));
    }

    [Fact]
    public async Task VentaService_NoVendeProductosInactivos()
    {
        var m = new VentasFalso();
        var productos = new ProductoService(m, m);
        var ventas = new VentaService(m, m, m, m);
        var pargo = await productos.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);   // 140.00
        await m.AgregarAsync(new Lote(pargo.Id, "L-1", 50m, DateTime.UtcNow.AddDays(-1))); // hay inventario: el rechazo es solo por inactivo
        await productos.CambiarEstadoAsync(pargo.Id, false);

        await Assert.ThrowsAsync<DomainException>(() =>
            ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 2m) }));
        Assert.Empty(m.Ventas);

        await productos.CambiarEstadoAsync(pargo.Id, true);
        var ticket = await ventas.RegistrarAsync(1, "Ana", new[] { new LineaVentaSolicitud(pargo.Id, 2m) });

        Assert.Equal(280m, ticket.Total);
    }

    // ------------------------------------------------------------ Auditoría
    [Fact]
    public void AuditLog_Crear_RecortaTextosLargosYUsaSistemaSinNombre()
    {
        var largo = new string('x', 5000);

        var log = AuditLog.Crear(DateTime.UtcNow, null, " ", "Modificado", "Producto", "7", "PrecioPorLibra", largo, largo);

        Assert.Equal("Sistema", log.UsuarioNombre);
        Assert.Equal(2000, log.ValorAnterior!.Length);
        Assert.Equal(2000, log.ValorNuevo!.Length);
        Assert.Equal("Producto", log.Entidad);
    }

    [Fact]
    public void AuditLog_Crear_ExigeAccionYEntidad()
    {
        Assert.Throws<DomainException>(() => AuditLog.Crear(DateTime.UtcNow, 1, "Ana", " ", "Producto"));
        Assert.Throws<DomainException>(() => AuditLog.Crear(DateTime.UtcNow, 1, "Ana", "Creado", ""));
    }

    [Fact]
    public async Task AuditoriaService_RegistraConElUsuarioActualOElIndicado()
    {
        var repo = new AuditoriaFalso();
        var servicio = new AuditoriaService(repo, new UsuarioFalso(), repo);

        await servicio.RegistrarAsync("Permisos actualizados", "Rol", "Cajero", "Agregados: Ventas.Crear");
        await servicio.RegistrarAsync("Inicio de sesión fallido", "Sesión", null, "Usuario: x", "Anónimo");

        Assert.Equal(2, repo.Datos.Count);
        Assert.Equal(5, repo.Datos[0].UsuarioId);
        Assert.Equal("Ana Pérez", repo.Datos[0].UsuarioNombre);
        Assert.Equal("Agregados: Ventas.Crear", repo.Datos[0].ValorNuevo);
        Assert.Equal("Anónimo", repo.Datos[1].UsuarioNombre);
    }
}
