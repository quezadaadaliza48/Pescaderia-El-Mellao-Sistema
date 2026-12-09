using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Suplidores;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

/// <summary>Paginación y búsqueda, edición de productos y suplidores, y número de ticket.</summary>
public class MejorasTests
{
    // ------------------------------------------------------------ repositorios falsos
    private sealed class ProductosFalso : IProductoRepositorio, IUnitOfWork
    {
        public List<Producto> Datos { get; } = new();
        public int Guardados { get; private set; }

        public Task<IReadOnlyList<Producto>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Producto>>(Datos.ToList());
        public Task<Producto?> ObtenerAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Datos.FirstOrDefault(p => p.Id == id));
        public Task AgregarAsync(Producto producto, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(producto, Datos.Count + 1);
            Datos.Add(producto);
            return Task.CompletedTask;
        }
        public void Actualizar(Producto producto) { }
        public void Eliminar(Producto producto) => Datos.Remove(producto);
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    private sealed class SuplidoresFalso : ISuplidorRepositorio, IUnitOfWork
    {
        public List<Suplidor> Datos { get; } = new();
        public int Guardados { get; private set; }

        public Task<IReadOnlyList<Suplidor>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Suplidor>>(Datos.ToList());
        public Task<Suplidor?> ObtenerAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Datos.FirstOrDefault(s => s.Id == id));
        public Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default)
            => Task.FromResult(Datos.Any(s => s.Nombre == nombre));
        public Task<bool> TieneLotesAsync(int suplidorId, CancellationToken ct = default) => Task.FromResult(false);
        public Task AgregarAsync(Suplidor suplidor, CancellationToken ct = default)
        {
            DominioSprintTests.ConId(suplidor, Datos.Count + 1);
            Datos.Add(suplidor);
            return Task.CompletedTask;
        }
        public void Actualizar(Suplidor suplidor) { }
        public void Eliminar(Suplidor suplidor) => Datos.Remove(suplidor);
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    /// <summary>Registra con qué parámetros el servicio consulta el repositorio.</summary>
    private sealed class ListadosFalso : IListadosRepositorio
    {
        public string? TextoRecibido { get; private set; }
        public int PaginaRecibida { get; private set; }
        public int TamanoRecibido { get; private set; }
        public DateTime DesdeRecibido { get; private set; }
        public DateTime HastaRecibido { get; private set; }

        public Task<Pagina<ProductoDto>> BuscarProductosAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
        {
            Registrar(texto, pagina, tamano);
            return Task.FromResult(Pagina<ProductoDto>.Vacia(tamano));
        }
        public Task<Pagina<SuplidorDto>> BuscarSuplidoresAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
        {
            Registrar(texto, pagina, tamano);
            return Task.FromResult(Pagina<SuplidorDto>.Vacia(tamano));
        }
        public Task<Pescaderia.Application.Listados.Pagina<Pescaderia.Application.Inventario.EntradaDto>> BuscarEntradasAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
        {
            Registrar(texto, pagina, tamano);
            return Task.FromResult(Pagina<Pescaderia.Application.Inventario.EntradaDto>.Vacia(tamano));
        }
        public Task<Pagina<AuditLogDto>> BuscarAuditoriaAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano, CancellationToken ct = default)
        {
            Registrar(texto, pagina, tamano);
            DesdeRecibido = desdeUtc;
            HastaRecibido = hastaUtc;
            return Task.FromResult(Pagina<AuditLogDto>.Vacia(tamano));
        }
        public Task<VentasPaginadas> BuscarVentasAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano, CancellationToken ct = default)
        {
            Registrar(texto, pagina, tamano);
            DesdeRecibido = desdeUtc;
            HastaRecibido = hastaUtc;
            return Task.FromResult(new VentasPaginadas(Pagina<VentaResumenDto>.Vacia(tamano), 0m, 0m));
        }

        private void Registrar(string? texto, int pagina, int tamano)
        {
            TextoRecibido = texto;
            PaginaRecibida = pagina;
            TamanoRecibido = tamano;
        }
    }

    // ------------------------------------------------------------ Pagina
    [Fact]
    public void Pagina_CalculaRangoYTotales()
    {
        var pagina = new Pagina<int>(new[] { 1, 2, 3 }, 2, 3, 10);

        Assert.Equal(4, pagina.TotalPaginas);
        Assert.Equal(4, pagina.Desde);
        Assert.Equal(6, pagina.Hasta);
        Assert.True(pagina.HayAnterior);
        Assert.True(pagina.HaySiguiente);
    }

    [Fact]
    public void Pagina_UltimaPagina_NoTieneSiguienteYAcotaElRango()
    {
        var pagina = new Pagina<int>(new[] { 1 }, 3, 10, 21);

        Assert.Equal(3, pagina.TotalPaginas);
        Assert.Equal(21, pagina.Desde);
        Assert.Equal(21, pagina.Hasta);
        Assert.False(pagina.HaySiguiente);
    }

    [Fact]
    public void Pagina_ConItemsNulosYValoresInvalidos_NoFalla()
    {
        var pagina = new Pagina<int>(null, 0, 0, -5);

        Assert.Empty(pagina.Items);
        Assert.Equal(1, pagina.PaginaActual);
        Assert.Equal(1, pagina.TamanoPagina);
        Assert.Equal(0, pagina.TotalRegistros);
        Assert.Equal(1, pagina.TotalPaginas);
        Assert.Equal(0, pagina.Desde);
        Assert.Equal(0, pagina.Hasta);
    }

    [Fact]
    public void Pagina_FueraDeRango_SeAjustaALaUltimaPagina()
    {
        var pagina = new Pagina<int>(Array.Empty<int>(), 99, 10, 25);

        Assert.Equal(3, pagina.PaginaActual);
        Assert.Equal(1, Pagina<int>.PaginaValida(-4, 10, 25));
        Assert.Equal(1, Pagina<int>.PaginaValida(5, 10, 0));
    }

    // ------------------------------------------------------------ ListadosService
    [Fact]
    public void ListadosService_NormalizaPaginaTamanoYTexto()
    {
        Assert.Equal(1, ListadosService.NormalizarPagina(null));
        Assert.Equal(1, ListadosService.NormalizarPagina(0));
        Assert.Equal(1, ListadosService.NormalizarPagina(-3));
        Assert.Equal(4, ListadosService.NormalizarPagina(4));

        Assert.Equal(10, ListadosService.NormalizarTamano(null));
        Assert.Equal(10, ListadosService.NormalizarTamano(0));
        Assert.Equal(100, ListadosService.NormalizarTamano(500));
        Assert.Equal(25, ListadosService.NormalizarTamano(25));

        Assert.Null(ListadosService.Limpiar("   "));
        Assert.Null(ListadosService.Limpiar(null));
        Assert.Equal("pargo", ListadosService.Limpiar("  pargo "));
    }

    [Fact]
    public async Task ListadosService_Productos_LimpiaTextoYNormalizaParametros()
    {
        var repo = new ListadosFalso();

        await new ListadosService(repo).ProductosAsync("  pargo ", 0, 500);

        Assert.Equal("pargo", repo.TextoRecibido);
        Assert.Equal(1, repo.PaginaRecibida);
        Assert.Equal(100, repo.TamanoRecibido);
    }

    [Fact]
    public async Task ListadosService_Ventas_CorrigeUnPeriodoInvertido()
    {
        var repo = new ListadosFalso();

        await new ListadosService(repo).VentasAsync(new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 5), " T-12 ", null);

        Assert.True(repo.DesdeRecibido < repo.HastaRecibido);
        Assert.Equal("T-12", repo.TextoRecibido);
        Assert.Equal(1, repo.PaginaRecibida);
        Assert.Equal(ListadosService.TamanoPorDefecto, repo.TamanoRecibido);
    }

    [Fact]
    public async Task ListadosService_Auditoria_UsaTamanoPorDefectoDe25YCorrigeElPeriodo()
    {
        var repo = new ListadosFalso();

        await new ListadosService(repo).AuditoriaAsync(new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 1), " Producto ", 0);

        Assert.True(repo.DesdeRecibido < repo.HastaRecibido);
        Assert.Equal("Producto", repo.TextoRecibido);
        Assert.Equal(1, repo.PaginaRecibida);
        Assert.Equal(25, repo.TamanoRecibido);
    }

    // ------------------------------------------------------------ Dominio
    [Fact]
    public void Suplidor_Actualizar_CambiaYLimpiaLosDatos()
    {
        var s = new Suplidor("Pescados del Sur", "809-555-0101", null, null);

        s.Actualizar("  Pescados del Norte ", " ", "ventas@norte.do", "  Puerto Plata ");

        Assert.Equal("Pescados del Norte", s.Nombre);
        Assert.Null(s.Telefono);
        Assert.Equal("ventas@norte.do", s.Correo);
        Assert.Equal("Puerto Plata", s.Direccion);
    }

    [Fact]
    public void Suplidor_Actualizar_ValidaNombreYCorreo()
    {
        var s = new Suplidor("Pescados del Sur", null, null, null);

        Assert.Throws<DomainException>(() => s.Actualizar(" ", null, null, null));
        Assert.Throws<DomainException>(() => s.Actualizar("Pescados del Sur", null, "sin-arroba", null));
        Assert.Equal("Pescados del Sur", s.Nombre);
    }

    [Fact]
    public void Producto_ActualizarDatos_NormalizaYValida()
    {
        var p = new Producto("Pargo", "Pescado", 140m);

        p.ActualizarDatos("  Pargo rojo ", " Pescado fresco ");

        Assert.Equal("Pargo rojo", p.Nombre);
        Assert.Equal("Pescado fresco", p.Categoria);
        Assert.Throws<DomainException>(() => p.ActualizarDatos(" ", "Pescado"));
        Assert.Throws<DomainException>(() => p.ActualizarDatos("Pargo", ""));
        Assert.Equal("Pargo rojo", p.Nombre);
    }

    [Fact]
    public void Venta_FormatearNumero_RellenaSeisDigitos()
    {
        Assert.Equal("T-000012", Venta.FormatearNumero(12));
        Assert.Equal("T-123456", Venta.FormatearNumero(123456));
    }

    // ------------------------------------------------------------ ProductoService
    [Fact]
    public async Task Productos_Actualizar_CambiaDatosYRecalculaElPrecio()
    {
        var m = new ProductosFalso();
        var servicio = new ProductoService(m, m);
        var creado = await servicio.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);   // 140.00

        var dto = await servicio.ActualizarAsync(creado.Id, "Pargo rojo", "Pescado", 200m, 50m);

        Assert.Equal("Pargo rojo", dto.Nombre);
        Assert.Equal(300.00m, dto.PrecioPorLibra);   // 200 x 1.50
        Assert.Equal(200m, dto.CostoPorLibra);
        Assert.Equal(2, m.Guardados);
    }

    [Fact]
    public async Task Productos_Actualizar_ConElMismoNombre_NoEsDuplicado()
    {
        var m = new ProductosFalso();
        var servicio = new ProductoService(m, m);
        var creado = await servicio.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);

        var dto = await servicio.ActualizarAsync(creado.Id, "pargo", "Pescado", 110m, 40m);

        Assert.Equal("pargo", dto.Nombre);
    }

    [Fact]
    public async Task Productos_Actualizar_NombreDeOtroProducto_Falla()
    {
        var m = new ProductosFalso();
        var servicio = new ProductoService(m, m);
        await servicio.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);
        var mero = await servicio.CrearConCostoAsync("Mero", "Pescado", 150m, 40m);

        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(mero.Id, " PARGO ", "Pescado", 150m, 40m));
    }

    [Fact]
    public async Task Productos_Actualizar_ProductoInexistente_LanzaKeyNotFound()
    {
        var m = new ProductosFalso();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => new ProductoService(m, m).ActualizarAsync(99, "X", "Y", 10m, 10m));
    }

    [Fact]
    public async Task Productos_Crear_NombreDuplicado_Falla()
    {
        var m = new ProductosFalso();
        var servicio = new ProductoService(m, m);
        await servicio.CrearConCostoAsync("Pargo", "Pescado", 100m, 40m);

        await Assert.ThrowsAsync<DomainException>(() => servicio.CrearConCostoAsync(" pargo", "Pescado", 90m, 30m));
        Assert.Single(m.Datos);
    }

    // ------------------------------------------------------------ SuplidorService
    [Fact]
    public async Task Suplidores_Actualizar_CambiaLosDatos()
    {
        var m = new SuplidoresFalso();
        var servicio = new SuplidorService(m, m);
        var creado = await servicio.CrearAsync("Pescados del Sur", null, null, null);

        var dto = await servicio.ActualizarAsync(creado.Id, "Pescados del Sur SRL", "809-555-0101", "ventas@sur.do", null);

        Assert.Equal("Pescados del Sur SRL", dto.Nombre);
        Assert.Equal("809-555-0101", (await servicio.ObtenerAsync(creado.Id)).Telefono);
        Assert.Equal(2, m.Guardados);
    }

    [Fact]
    public async Task Suplidores_Actualizar_NombreDeOtroSuplidor_Falla()
    {
        var m = new SuplidoresFalso();
        var servicio = new SuplidorService(m, m);
        await servicio.CrearAsync("Pescados del Sur", null, null, null);
        var otro = await servicio.CrearAsync("Mariscos del Caribe", null, null, null);

        await Assert.ThrowsAsync<DomainException>(() => servicio.ActualizarAsync(otro.Id, "pescados del sur", null, null, null));
    }

    [Fact]
    public async Task Suplidores_ActualizarYObtener_Inexistente_LanzaKeyNotFound()
    {
        var m = new SuplidoresFalso();
        var servicio = new SuplidorService(m, m);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ActualizarAsync(7, "X", null, null, null));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.ObtenerAsync(7));
    }
}
