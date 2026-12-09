using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Abstractions;

public interface IAuditoriaRepositorio
{
    Task AgregarAsync(AuditLog registro, CancellationToken ct = default);
}
