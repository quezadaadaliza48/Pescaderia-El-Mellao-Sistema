using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Suplidores;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

/// <summary>Lecturas paginadas con búsqueda: filtran y paginan en SQL Server, sin seguimiento de cambios.</summary>
public class ListadosRepositorio : IListadosRepositorio
{
    private readonly AppDbContext _db;
    public ListadosRepositorio(AppDbContext db) => _db = db;

    public async Task<Pagina<ProductoDto>> BuscarProductosAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
    {
        var consulta = _db.Productos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(t) || p.Categoria.Contains(t));
        }

        var total = await consulta.CountAsync(ct);
        var actual = Pagina<ProductoDto>.PaginaValida(pagina, tamano, total);
        var filas = await consulta
            .OrderBy(p => p.Categoria).ThenBy(p => p.Nombre)
            .Skip((actual - 1) * tamano).Take(tamano)
            .ToListAsync(ct);

        return new Pagina<ProductoDto>(filas.Select(ProductoDto.Desde).ToList(), actual, tamano, total);
    }

    public async Task<Pagina<SuplidorDto>> BuscarSuplidoresAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
    {
        var consulta = _db.Suplidores.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(s => s.Nombre.Contains(t)
                || (s.Telefono != null && s.Telefono.Contains(t))
                || (s.Correo != null && s.Correo.Contains(t)));
        }

        var total = await consulta.CountAsync(ct);
        var actual = Pagina<SuplidorDto>.PaginaValida(pagina, tamano, total);
        var filas = await consulta
            .OrderBy(s => s.Nombre)
            .Skip((actual - 1) * tamano).Take(tamano)
            .ToListAsync(ct);

        return new Pagina<SuplidorDto>(filas.Select(SuplidorDto.Desde).ToList(), actual, tamano, total);
    }

    public async Task<Pagina<EntradaDto>> BuscarEntradasAsync(string? texto, int pagina, int tamano, CancellationToken ct = default)
    {
        var consulta = _db.Lotes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(l => l.Codigo.Contains(t)
                || l.Producto!.Nombre.Contains(t)
                || (l.Suplidor != null && l.Suplidor.Nombre.Contains(t)));
        }

        var total = await consulta.CountAsync(ct);
        var actual = Pagina<EntradaDto>.PaginaValida(pagina, tamano, total);
        var filas = await consulta
            .OrderByDescending(l => l.FechaEntradaUtc)
            .Skip((actual - 1) * tamano).Take(tamano)
            .Select(l => new EntradaDto(
                l.Id, l.Codigo, l.Producto!.Nombre,
                l.Suplidor != null ? l.Suplidor.Nombre : "—",
                l.PesoInicialLb, l.CostoPorLibra, l.FechaEntradaUtc))
            .ToListAsync(ct);

        return new Pagina<EntradaDto>(filas, actual, tamano, total);
    }

    public async Task<Pagina<AuditLogDto>> BuscarAuditoriaAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano,
        CancellationToken ct = default)
    {
        var consulta = _db.AuditLogs.AsNoTracking().Where(a => a.FechaUtc >= desdeUtc && a.FechaUtc < hastaUtc);
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(a => a.UsuarioNombre.Contains(t)
                || a.Accion.Contains(t)
                || a.Entidad.Contains(t)
                || (a.Campo != null && a.Campo.Contains(t))
                || a.EntidadId == t);
        }

        var total = await consulta.CountAsync(ct);
        var actual = Pagina<AuditLogDto>.PaginaValida(pagina, tamano, total);
        var filas = await consulta
            .OrderByDescending(a => a.FechaUtc).ThenByDescending(a => a.Id)
            .Skip((actual - 1) * tamano).Take(tamano)
            .Select(a => new AuditLogDto(a.Id, a.FechaUtc, a.UsuarioNombre, a.Accion, a.Entidad, a.EntidadId, a.Campo,
                a.ValorAnterior, a.ValorNuevo))
            .ToListAsync(ct);

        return new Pagina<AuditLogDto>(filas, actual, tamano, total);
    }

    public async Task<VentasPaginadas> BuscarVentasAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano,
        CancellationToken ct = default)
    {
        var consulta = _db.Ventas.AsNoTracking().Where(v => v.FechaUtc >= desdeUtc && v.FechaUtc < hastaUtc);
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            // El número de ticket (T-000012) se deriva del Id: se busca por los dígitos escritos.
            var digitos = new string(t.Where(char.IsDigit).ToArray());
            var id = digitos.Length > 0 && int.TryParse(digitos, out var n) ? n : 0;
            consulta = consulta.Where(v => v.CajeroNombre.Contains(t) || v.ClienteNombre.Contains(t) || (id > 0 && v.Id == id));
        }

        var total = await consulta.CountAsync(ct);
        // Los ingresos y las libras no incluyen las ventas devueltas (delivery).
        var efectivas = consulta.Where(v => v.Estado == EstadoVenta.Completada);
        var ingresos = await efectivas.SumAsync(v => (decimal?)v.Total, ct) ?? 0m;
        var libras = await efectivas.SelectMany(v => v.Detalles).SumAsync(d => (decimal?)d.PesoLb, ct) ?? 0m;

        var actual = Pagina<VentaResumenDto>.PaginaValida(pagina, tamano, total);
        var filas = await consulta
            .OrderByDescending(v => v.FechaUtc)
            .Skip((actual - 1) * tamano).Take(tamano)
            .Select(v => new
            {
                v.Id,
                v.FechaUtc,
                v.CajeroNombre,
                v.ClienteNombre,
                v.Total,
                v.Tipo,
                v.Estado,
                Lineas = v.Detalles.Count(),
                Libras = v.Detalles.Sum(d => d.PesoLb)
            })
            .ToListAsync(ct);

        var items = filas
            .Select(f => new VentaResumenDto(f.Id, Venta.FormatearNumero(f.Id), f.FechaUtc, f.CajeroNombre, f.Total, f.Lineas, f.Libras)
            {
                Tipo = f.Tipo,
                Estado = f.Estado,
                Cliente = f.ClienteNombre
            })
            .ToList();

        return new VentasPaginadas(new Pagina<VentaResumenDto>(items, actual, tamano, total), ingresos, libras);
    }
}
