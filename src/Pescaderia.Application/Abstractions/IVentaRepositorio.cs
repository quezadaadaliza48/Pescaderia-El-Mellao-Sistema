using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

/// <summary>
/// Ventas: Agregar, Obtener/Listar y Actualizar (p. ej. devoluciones). No tiene Eliminar a propósito:
/// una venta registrada es un documento contable y se conserva siempre.
/// </summary>
public interface IVentaRepositorio
{
    Task AgregarAsync(Venta venta, CancellationToken ct = default);
    Task<Venta?> ObtenerAsync(int id, CancellationToken ct = default);
    /// <summary>Misma venta pero con seguimiento de cambios, para modificarla y guardar con <see cref="IUnitOfWork"/>.</summary>
    Task<Venta?> ObtenerParaActualizarAsync(int id, CancellationToken ct = default);
    /// <summary>Ventas con fecha en [desdeUtc, hastaUtc), con sus líneas.</summary>
    Task<IReadOnlyList<Venta>> ListarEntreAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct = default);
    /// <summary>Marca la venta como modificada; se persiste con <see cref="IUnitOfWork"/>.</summary>
    void Actualizar(Venta venta);
}
