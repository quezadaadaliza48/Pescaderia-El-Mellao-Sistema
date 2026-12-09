using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Entities;
using Pescaderia.Infrastructure.Persistence;

namespace Pescaderia.Infrastructure.Repositorios;

public class AuditoriaRepositorio : IAuditoriaRepositorio
{
    private readonly AppDbContext _db;
    public AuditoriaRepositorio(AppDbContext db) => _db = db;

    public async Task AgregarAsync(AuditLog registro, CancellationToken ct = default)
        => await _db.AuditLogs.AddAsync(registro, ct);
}
