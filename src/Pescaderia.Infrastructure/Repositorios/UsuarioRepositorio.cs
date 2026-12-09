using Microsoft.EntityFrameworkCore;
using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly AppDbContext _db;
    public UsuarioRepositorio(AppDbContext db) => _db = db;

    // Con seguimiento de cambios: el inicio de sesión guarda el conteo de intentos fallidos
    // y la administración de usuarios edita la entidad cargada.
    public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);

    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<Usuario>> ListarUsuariosAsync(CancellationToken ct = default)
        => await _db.Usuarios.AsNoTracking().OrderBy(u => u.NombreUsuario).ToListAsync(ct);

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
        => await _db.Usuarios.AddAsync(usuario, ct);
}
