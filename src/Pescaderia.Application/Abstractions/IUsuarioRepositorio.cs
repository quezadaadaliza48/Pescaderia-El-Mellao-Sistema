using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

public interface IUsuarioRepositorio
{
    /// <summary>Con seguimiento de cambios: el inicio de sesión guarda el conteo de intentos fallidos.</summary>
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Usuario>> ListarUsuariosAsync(CancellationToken ct = default);
    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
}
