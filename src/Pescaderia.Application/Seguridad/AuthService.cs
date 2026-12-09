using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Seguridad;

/// <summary>Inicio de sesión y roles (HU-10).</summary>
public class AuthService
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public AuthService(IUsuarioRepositorio usuarios, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _uow = uow;
    }

    /// <summary>
    /// Devuelve el usuario si las credenciales son correctas y está activo; si no, null.
    /// Tras <see cref="Usuario.MaxIntentosFallidos"/> intentos fallidos la cuenta se bloquea temporalmente
    /// y se lanza <see cref="DomainException"/> con el tiempo restante.
    /// </summary>
    public async Task<UsuarioDto?> AutenticarAsync(string nombreUsuario, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(password)) return null;

        var usuario = await _usuarios.ObtenerPorNombreUsuarioAsync(nombreUsuario.Trim().ToLowerInvariant(), ct);
        if (usuario is null || !usuario.Activo) return null;

        var ahora = DateTime.UtcNow;
        if (usuario.EstaBloqueado(ahora)) throw CuentaBloqueada(usuario, ahora);

        if (!_hasher.Verificar(usuario.PasswordHash, password))
        {
            usuario.RegistrarIntentoFallido(ahora);
            await _uow.GuardarCambiosAsync(ct);
            if (usuario.EstaBloqueado(ahora)) throw CuentaBloqueada(usuario, ahora);
            return null;
        }

        if (usuario.RegistrarAccesoExitoso()) await _uow.GuardarCambiosAsync(ct);
        return UsuarioDto.Desde(usuario);
    }

    private static DomainException CuentaBloqueada(Usuario usuario, DateTime ahora)
        => new($"La cuenta está bloqueada temporalmente por intentos fallidos. Intente de nuevo en {usuario.MinutosDeBloqueoRestantes(ahora)} minuto(s).");

    public async Task<UsuarioDto> CrearUsuarioAsync(string nombreUsuario, string nombreCompleto, string password, string rol, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            throw new DomainException("La contraseña debe tener al menos 8 caracteres.");
        if (!Enum.TryParse<Rol>(rol, ignoreCase: true, out var rolValido))
            throw new DomainException("El rol no es válido.");
        if (await _usuarios.ObtenerPorNombreUsuarioAsync(nombreUsuario.Trim().ToLowerInvariant(), ct) is not null)
            throw new DomainException("Ya existe un usuario con ese nombre.");

        var usuario = new Usuario(nombreUsuario, nombreCompleto, _hasher.Hash(password), rolValido);
        await _usuarios.AgregarAsync(usuario, ct);
        await _uow.GuardarCambiosAsync(ct);
        return UsuarioDto.Desde(usuario);
    }
}
