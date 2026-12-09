using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Productos;

public sealed record ProductoDto(int Id, string Nombre, string Categoria, decimal PrecioPorLibra,
    decimal CostoPorLibra = 0, decimal PorcentajeGanancia = 0)
{
    /// <summary>Un producto inactivo no se vende ni se recibe como mercancía.</summary>
    public bool Activo { get; init; } = true;

    /// <summary>Existencia mínima en libras: por debajo de ella el sistema avisa (HU-11).</summary>
    public decimal StockMinimoLb { get; init; }

    /// <summary>Descripción del catálogo digital (HU-09).</summary>
    public string? Descripcion { get; init; }

    public static ProductoDto Desde(Producto p)
        => new(p.Id, p.Nombre, p.Categoria, p.PrecioPorLibra, p.CostoPorLibra, p.PorcentajeGanancia)
        {
            Activo = p.Activo,
            StockMinimoLb = p.StockMinimoLb,
            Descripcion = p.Descripcion
        };
}
