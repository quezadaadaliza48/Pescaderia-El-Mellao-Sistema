using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Seguridad;

public sealed record UsuarioDto(int Id, string NombreUsuario, string NombreCompleto, string Rol)
{
    public static UsuarioDto Desde(Usuario u) => new(u.Id, u.NombreUsuario, u.NombreCompleto, u.Rol.ToString());
}
