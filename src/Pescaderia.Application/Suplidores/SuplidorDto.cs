using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Suplidores;

public sealed record SuplidorDto(int Id, string Nombre, string? Telefono, string? Correo, string? Direccion)
{
    public bool Activo { get; init; } = true;

    public static SuplidorDto Desde(Suplidor s) => new(s.Id, s.Nombre, s.Telefono, s.Correo, s.Direccion) { Activo = s.Activo };
}
