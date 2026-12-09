using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Suplidores;
using Pescaderia.Application.Ventas;

namespace Pescaderia.Application.Listados;

/// <summary>Listados con búsqueda y paginación. Normaliza los parámetros que llegan de la URL.</summary>
public class ListadosService
{
    public const int TamanoPorDefecto = 10;
    public const int TamanoMaximo = 100;

    private readonly IListadosRepositorio _repositorio;

    public ListadosService(IListadosRepositorio repositorio) => _repositorio = repositorio;

    public Task<Pagina<ProductoDto>> ProductosAsync(string? texto, int? pagina, int? tamano = null, CancellationToken ct = default)
        => _repositorio.BuscarProductosAsync(Limpiar(texto), NormalizarPagina(pagina), NormalizarTamano(tamano), ct);

    public Task<Pagina<SuplidorDto>> SuplidoresAsync(string? texto, int? pagina, int? tamano = null, CancellationToken ct = default)
        => _repositorio.BuscarSuplidoresAsync(Limpiar(texto), NormalizarPagina(pagina), NormalizarTamano(tamano), ct);

    public Task<Pagina<EntradaDto>> EntradasAsync(string? texto, int? pagina, int? tamano = null, CancellationToken ct = default)
        => _repositorio.BuscarEntradasAsync(Limpiar(texto), NormalizarPagina(pagina), NormalizarTamano(tamano), ct);

    /// <summary>Ventas entre dos días calendario (hora local del servidor). Si el período llega invertido se corrige.</summary>
    public Task<VentasPaginadas> VentasAsync(DateOnly desde, DateOnly hasta, string? texto, int? pagina,
        int? tamano = null, CancellationToken ct = default)
    {
        if (hasta < desde) (desde, hasta) = (hasta, desde);

        var (desdeUtc, _) = VentaService.RangoUtc(desde);
        var (_, hastaUtc) = VentaService.RangoUtc(hasta);
        return _repositorio.BuscarVentasAsync(desdeUtc, hastaUtc, Limpiar(texto), NormalizarPagina(pagina), NormalizarTamano(tamano), ct);
    }

    /// <summary>Bitácora entre dos días calendario (hora local del servidor).</summary>
    public Task<Pagina<AuditLogDto>> AuditoriaAsync(DateOnly desde, DateOnly hasta, string? texto, int? pagina,
        int? tamano = null, CancellationToken ct = default)
    {
        if (hasta < desde) (desde, hasta) = (hasta, desde);

        var (desdeUtc, _) = VentaService.RangoUtc(desde);
        var (_, hastaUtc) = VentaService.RangoUtc(hasta);
        return _repositorio.BuscarAuditoriaAsync(desdeUtc, hastaUtc, Limpiar(texto), NormalizarPagina(pagina), NormalizarTamano(tamano ?? 25), ct);
    }

    public static int NormalizarPagina(int? pagina) => (pagina is null or < 1) ? 1 : pagina.Value;

    public static int NormalizarTamano(int? tamano)
        => (tamano is null or < 1) ? TamanoPorDefecto : Math.Min(tamano.Value, TamanoMaximo);

    public static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
