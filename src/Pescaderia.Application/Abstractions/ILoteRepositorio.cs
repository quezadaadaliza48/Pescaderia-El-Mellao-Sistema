using Pescaderia.Application.Inventario;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

/// <summary>
/// CRUD de lotes y de sus salidas: Agregar (crear), Obtener/Listar (leer), Actualizar y Eliminar.
/// Los cambios se persisten con <see cref="IUnitOfWork"/>.
/// </summary>
public interface ILoteRepositorio
{
    Task AgregarAsync(Lote lote, CancellationToken ct = default);
    /// <summary>Lote con seguimiento de cambios, o null si no existe.</summary>
    Task<Lote?> ObtenerAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<EntradaDto>> ListarEntradasRecientesAsync(int cantidad, CancellationToken ct = default);
    Task<IReadOnlyList<ExistenciaDto>> ListarExistenciasAsync(CancellationToken ct = default);
    /// <summary>Marca el lote como modificado.</summary>
    void Actualizar(Lote lote);
    /// <summary>Marca el lote para eliminarlo.</summary>
    void Eliminar(Lote lote);

    /// <summary>Lotes del producto con peso disponible, del más antiguo al más nuevo (orden FIFO / PEPS), con seguimiento.</summary>
    Task<IReadOnlyList<Lote>> ListarDisponiblesFifoAsync(int productoId, CancellationToken ct = default);

    /// <summary>Registra el peso que una venta sacó de un lote (HU-19).</summary>
    Task AgregarSalidaAsync(SalidaLote salida, CancellationToken ct = default);
    /// <summary>Salidas de una venta, con su lote y con seguimiento, para devolver el peso si la venta se devuelve.</summary>
    Task<IReadOnlyList<SalidaLote>> ListarSalidasDeVentaAsync(int ventaId, CancellationToken ct = default);
}
