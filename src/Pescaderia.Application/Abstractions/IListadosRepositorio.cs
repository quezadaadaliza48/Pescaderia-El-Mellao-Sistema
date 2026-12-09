using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Suplidores;

namespace Pescaderia.Application.Abstractions;

/// <summary>Consultas de lectura con búsqueda y paginación para las pantallas de listado.</summary>
public interface IListadosRepositorio
{
    Task<Pagina<ProductoDto>> BuscarProductosAsync(string? texto, int pagina, int tamano, CancellationToken ct = default);
    Task<Pagina<SuplidorDto>> BuscarSuplidoresAsync(string? texto, int pagina, int tamano, CancellationToken ct = default);
    Task<Pagina<EntradaDto>> BuscarEntradasAsync(string? texto, int pagina, int tamano, CancellationToken ct = default);

    /// <summary>Bitácora entre dos instantes UTC [desde, hasta); el texto busca por usuario, acción, entidad o campo.</summary>
    Task<Pagina<AuditLogDto>> BuscarAuditoriaAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano,
        CancellationToken ct = default);

    /// <summary>Ventas con fecha en [desdeUtc, hastaUtc); el texto busca por cajero o por número de ticket.</summary>
    Task<VentasPaginadas> BuscarVentasAsync(DateTime desdeUtc, DateTime hastaUtc, string? texto, int pagina, int tamano,
        CancellationToken ct = default);
}
