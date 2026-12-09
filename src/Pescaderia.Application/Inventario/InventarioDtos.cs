namespace Pescaderia.Application.Inventario;

public sealed record EntradaDto(int LoteId, string CodigoLote, string Producto, string Suplidor,
    decimal PesoLb, decimal CostoPorLibra, DateTime FechaUtc)
{
    public DateTime FechaLocal => DateTime.SpecifyKind(FechaUtc, DateTimeKind.Utc).ToLocalTime();
}

public sealed record ExistenciaDto(int ProductoId, string Producto, decimal PesoDisponibleLb);

/// <summary>Estado del inventario de un producto frente a su stock mínimo (HU-11).</summary>
public enum NivelStock
{
    Normal = 0,
    /// <summary>La cantidad libre es igual o menor que el stock mínimo: se está acabando.</summary>
    Bajo = 1,
    /// <summary>No queda nada libre para vender.</summary>
    Agotado = 2
}

/// <summary>Fila del inventario visible en la web: existencia, reservado, libre y alerta (HU-04, HU-11).</summary>
public sealed record InventarioItemDto(int ProductoId, string Producto, string Categoria, bool Activo,
    decimal ExistenciaLb, decimal ReservadoLb, decimal StockMinimoLb, decimal PrecioPorLibra)
{
    /// <summary>Libras libres = existencia − reservado (RF-02); nunca negativo.</summary>
    public decimal DisponibleLb => Math.Max(0m, ExistenciaLb - ReservadoLb);

    public NivelStock Nivel =>
        DisponibleLb <= 0m ? NivelStock.Agotado
        : StockMinimoLb > 0m && DisponibleLb <= StockMinimoLb ? NivelStock.Bajo
        : NivelStock.Normal;

    public bool RequiereAlerta => Nivel != NivelStock.Normal;

    /// <summary>Valor de lo que hay en existencia, a precio de venta.</summary>
    public decimal ValorVenta => Math.Round(ExistenciaLb * PrecioPorLibra, 2, MidpointRounding.AwayFromZero);

    public string NivelTexto => Nivel switch
    {
        NivelStock.Agotado => "Agotado",
        NivelStock.Bajo => "Stock bajo",
        _ => "Disponible"
    };
}

/// <summary>Totales del inventario para las tarjetas de la pantalla y el tablero.</summary>
public sealed record ResumenInventarioDto(int Productos, decimal LibrasEnExistencia, decimal LibrasReservadas,
    decimal ValorVenta, int Agotados, int StockBajo)
{
    public int TotalAlertas => Agotados + StockBajo;
}
