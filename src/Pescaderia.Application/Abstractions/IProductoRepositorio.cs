using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

/// <summary>CRUD de productos: Agregar (crear), Listar/Obtener (leer), Actualizar y Eliminar.</summary>
public interface IProductoRepositorio
{
    Task<IReadOnlyList<Producto>> ListarAsync(CancellationToken ct = default);
    Task<Producto?> ObtenerAsync(int id, CancellationToken ct = default);
    Task AgregarAsync(Producto producto, CancellationToken ct = default);
    /// <summary>Marca el producto como modificado; se persiste con <see cref="IUnitOfWork"/>.</summary>
    void Actualizar(Producto producto);
    /// <summary>Marca el producto para eliminarlo; se persiste con <see cref="IUnitOfWork"/>.</summary>
    void Eliminar(Producto producto);
}
