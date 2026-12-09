using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Suplidores;

/// <summary>Directorio de suplidores (HU-14): crear, consultar, actualizar, activar/desactivar y eliminar.</summary>
public class SuplidorService
{
    private readonly ISuplidorRepositorio _suplidores;
    private readonly IUnitOfWork _uow;

    public SuplidorService(ISuplidorRepositorio suplidores, IUnitOfWork uow)
    {
        _suplidores = suplidores;
        _uow = uow;
    }

    public async Task<IReadOnlyList<SuplidorDto>> ListarAsync(CancellationToken ct = default)
        => (await _suplidores.ListarAsync(ct)).Select(SuplidorDto.Desde).ToList();

    /// <summary>Suplidores que se pueden elegir al registrar mercancía (los activos).</summary>
    public async Task<IReadOnlyList<SuplidorDto>> ListarActivosAsync(CancellationToken ct = default)
        => (await _suplidores.ListarAsync(ct)).Where(s => s.Activo).Select(SuplidorDto.Desde).ToList();

    public async Task<SuplidorDto> CambiarEstadoAsync(int id, bool activo, CancellationToken ct = default)
    {
        var suplidor = await _suplidores.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Suplidor {id} no encontrado.");
        if (activo) suplidor.Activar(); else suplidor.Desactivar();
        _suplidores.Actualizar(suplidor);
        await _uow.GuardarCambiosAsync(ct);
        return SuplidorDto.Desde(suplidor);
    }

    public async Task<SuplidorDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var suplidor = await _suplidores.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Suplidor {id} no encontrado.");
        return SuplidorDto.Desde(suplidor);
    }

    public async Task<SuplidorDto> CrearAsync(string nombre, string? telefono, string? correo, string? direccion, CancellationToken ct = default)
    {
        var suplidor = new Suplidor(nombre, telefono, correo, direccion);
        if (await _suplidores.ExisteNombreAsync(suplidor.Nombre, ct))
            throw new DomainException("Ya existe un suplidor con ese nombre.");

        await _suplidores.AgregarAsync(suplidor, ct);
        await _uow.GuardarCambiosAsync(ct);
        return SuplidorDto.Desde(suplidor);
    }

    /// <summary>Edita los datos de un suplidor existente; el nombre no puede repetirse (HU-14).</summary>
    public async Task<SuplidorDto> ActualizarAsync(int id, string nombre, string? telefono, string? correo, string? direccion,
        CancellationToken ct = default)
    {
        var suplidor = await _suplidores.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Suplidor {id} no encontrado.");

        var buscado = (nombre ?? string.Empty).Trim();
        if (buscado.Length > 0)
        {
            var existentes = await _suplidores.ListarAsync(ct);
            if (existentes.Any(s => s.Id != id && string.Equals(s.Nombre, buscado, StringComparison.OrdinalIgnoreCase)))
                throw new DomainException("Ya existe un suplidor con ese nombre.");
        }

        suplidor.Actualizar(nombre!, telefono, correo, direccion);
        _suplidores.Actualizar(suplidor);
        await _uow.GuardarCambiosAsync(ct);
        return SuplidorDto.Desde(suplidor);
    }

    /// <summary>
    /// Elimina un suplidor del programa. Si ya tiene entradas de mercancía no se borra (se perdería el origen de
    /// los lotes, HU-21 trazabilidad): hay que desactivarlo, y así deja de aparecer al registrar nuevas entradas.
    /// </summary>
    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var suplidor = await _suplidores.ObtenerAsync(id, ct)
            ?? throw new KeyNotFoundException($"Suplidor {id} no encontrado.");

        if (await _suplidores.TieneLotesAsync(id, ct))
            throw new DomainException(
                $"No se puede eliminar al suplidor '{suplidor.Nombre}' porque tiene entradas de mercancía registradas. Desactívelo en su lugar.");

        _suplidores.Eliminar(suplidor);
        await _uow.GuardarCambiosAsync(ct);
    }
}
