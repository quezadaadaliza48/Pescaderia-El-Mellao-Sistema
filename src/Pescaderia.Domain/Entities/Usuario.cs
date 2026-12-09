using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>Usuario del sistema con un rol que define sus permisos (HU-10).</summary>
public class Usuario : EntidadBase
{
    /// <summary>Intentos fallidos consecutivos que bloquean la cuenta.</summary>
    public const int MaxIntentosFallidos = 5;

    /// <summary>Tiempo que dura el bloqueo temporal.</summary>
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);

    private Usuario()
    {
        NombreUsuario = string.Empty;
        NombreCompleto = string.Empty;
        PasswordHash = string.Empty;
    }

    public Usuario(string nombreUsuario, string nombreCompleto, string passwordHash, Rol rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario)) throw new DomainException("El nombre de usuario es obligatorio.");
        if (string.IsNullOrWhiteSpace(nombreCompleto)) throw new DomainException("El nombre completo es obligatorio.");
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new DomainException("La contraseña es obligatoria.");
        if (!Enum.IsDefined(typeof(Rol), rol)) throw new DomainException("El rol no es válido.");

        NombreUsuario = nombreUsuario.Trim().ToLowerInvariant();
        NombreCompleto = nombreCompleto.Trim();
        PasswordHash = passwordHash;
        Rol = rol;
        Activo = true;
    }

    public string NombreUsuario { get; private set; }
    public string NombreCompleto { get; private set; }
    public string PasswordHash { get; private set; }
    public Rol Rol { get; private set; }
    public bool Activo { get; private set; }

    /// <summary>Intentos fallidos de inicio de sesión desde el último acceso correcto.</summary>
    public int IntentosFallidos { get; private set; }

    /// <summary>Si tiene valor y es futura, la cuenta está bloqueada hasta esa hora (UTC).</summary>
    public DateTime? BloqueadoHastaUtc { get; private set; }

    /// <summary>Solo el administrador puede modificar precios (HU-03 / HU-10).</summary>
    public bool PuedeModificarPrecios => Rol == Rol.Administrador;

    public void Desactivar() => Activo = false;

    public void Activar() => Activo = true;

    public void Actualizar(string nombreCompleto, Rol rol)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto)) throw new DomainException("El nombre completo es obligatorio.");
        if (!Enum.IsDefined(typeof(Rol), rol)) throw new DomainException("El rol no es válido.");

        NombreCompleto = nombreCompleto.Trim();
        Rol = rol;
    }

    public void CambiarPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new DomainException("La contraseña es obligatoria.");
        PasswordHash = passwordHash;
    }

    public bool EstaBloqueado(DateTime ahoraUtc) => BloqueadoHastaUtc.HasValue && BloqueadoHastaUtc.Value > ahoraUtc;

    public int MinutosDeBloqueoRestantes(DateTime ahoraUtc)
        => EstaBloqueado(ahoraUtc) ? (int)Math.Ceiling((BloqueadoHastaUtc!.Value - ahoraUtc).TotalMinutes) : 0;

    /// <summary>Cuenta un intento fallido; al llegar al máximo bloquea la cuenta por <see cref="DuracionBloqueo"/>.</summary>
    public void RegistrarIntentoFallido(DateTime ahoraUtc)
    {
        // Un bloqueo ya vencido reinicia el conteo.
        if (BloqueadoHastaUtc.HasValue && BloqueadoHastaUtc.Value <= ahoraUtc)
        {
            BloqueadoHastaUtc = null;
            IntentosFallidos = 0;
        }

        IntentosFallidos++;
        if (IntentosFallidos >= MaxIntentosFallidos)
        {
            BloqueadoHastaUtc = ahoraUtc + DuracionBloqueo;
            IntentosFallidos = 0;
        }
    }

    /// <summary>Limpia el conteo tras un acceso correcto. Devuelve true si hubo algo que limpiar.</summary>
    public bool RegistrarAccesoExitoso()
    {
        if (IntentosFallidos == 0 && BloqueadoHastaUtc is null) return false;
        IntentosFallidos = 0;
        BloqueadoHastaUtc = null;
        return true;
    }

    public void Desbloquear()
    {
        IntentosFallidos = 0;
        BloqueadoHastaUtc = null;
    }
}
