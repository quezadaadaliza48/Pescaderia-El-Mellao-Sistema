using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

/// <summary>CRUD de suplidores: Agregar (crear), Listar/Obtener (leer), Actualizar y Eliminar.</summary>
public interface ISuplidorRepositorio
{
    Task<IReadOnlyList<Suplidor>> ListarAsync(CancellationToken ct = default);
    Task<Suplidor?> ObtenerAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default);
    /// <summary>Indica si el suplidor ya tiene entradas de mercancía (lotes); en ese caso no se puede eliminar.</summary>
    Task<bool> TieneLotesAsync(int suplidorId, CancellationToken ct = default);
    Task AgregarAsync(Suplidor suplidor, CancellationToken ct = default);
    /// <summary>Marca el suplidor como modificado; se persiste con <see cref="IUnitOfWork"/>.</summary>
    void Actualizar(Suplidor suplidor);
    /// <summary>Marca el suplidor para eliminarlo; se persiste con <see cref="IUnitOfWork"/>.</summary>
    void Eliminar(Suplidor suplidor);
}
