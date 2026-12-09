using Pescaderia.Application.Abstractions;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Inventario;

/// <summary>Registro de entrada de mercancía por peso; cada entrada crea un lote (HU-01, RN-01).</summary>
public class EntradaMercanciaService
{
    private readonly IProductoRepositorio _productos;
    private readonly ISuplidorRepositorio _suplidores;
    private readonly ILoteRepositorio _lotes;
    private readonly IUnitOfWork _uow;

    public EntradaMercanciaService(IProductoRepositorio productos, ISuplidorRepositorio suplidores,
        ILoteRepositorio lotes, IUnitOfWork uow)
    {
        _productos = productos;
        _suplidores = suplidores;
        _lotes = lotes;
        _uow = uow;
    }

    public async Task<EntradaDto> RegistrarAsync(int productoId, int suplidorId, decimal pesoLb, decimal costoPorLibra, CancellationToken ct = default)
    {
        var producto = await _productos.ObtenerAsync(productoId, ct)
            ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");
        var suplidor = await _suplidores.ObtenerAsync(suplidorId, ct)
            ?? throw new KeyNotFoundException($"Suplidor {suplidorId} no encontrado.");

        if (!producto.Activo) throw new DomainException($"El producto '{producto.Nombre}' está inactivo.");
        if (!suplidor.Activo) throw new DomainException($"El suplidor '{suplidor.Nombre}' está inactivo.");

        var ahora = DateTime.UtcNow;
        var codigo = $"L{ahora:yyyyMMddHHmmss}-{productoId}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
        var lote = new Lote(productoId, codigo, pesoLb, ahora, null, suplidorId, costoPorLibra);

        await _lotes.AgregarAsync(lote, ct);
        await _uow.GuardarCambiosAsync(ct);
        return new EntradaDto(lote.Id, lote.Codigo, producto.Nombre, suplidor.Nombre, pesoLb, costoPorLibra, ahora);
    }

    public Task<IReadOnlyList<EntradaDto>> RecientesAsync(int cantidad = 20, CancellationToken ct = default)
        => _lotes.ListarEntradasRecientesAsync(cantidad, ct);

    /// <summary>Inventario disponible por producto (suma del peso disponible de sus lotes).</summary>
    public Task<IReadOnlyList<ExistenciaDto>> ExistenciasAsync(CancellationToken ct = default)
        => _lotes.ListarExistenciasAsync(ct);
}
