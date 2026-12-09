using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>Lote de mercancía. Todo stock pertenece a un lote (RN-01).</summary>
public class Lote : EntidadBase
{
    private Lote() => Codigo = string.Empty;

    public Lote(int productoId, string codigo, decimal pesoInicialLb, DateTime fechaEntradaUtc, DateTime? fechaVencimientoUtc = null,
        int? suplidorId = null, decimal costoPorLibra = 0)
    {
        if (productoId <= 0) throw new DomainException("El lote debe pertenecer a un producto.");
        if (string.IsNullOrWhiteSpace(codigo)) throw new DomainException("El código del lote es obligatorio.");
        if (pesoInicialLb <= 0) throw new DomainException("El peso de entrada debe ser mayor que cero.");
        if (fechaVencimientoUtc is not null && fechaVencimientoUtc < fechaEntradaUtc)
            throw new DomainException("La fecha de vencimiento no puede ser anterior a la de entrada.");
        if (costoPorLibra < 0) throw new DomainException("El costo por libra no puede ser negativo.");

        ProductoId = productoId;
        Codigo = codigo.Trim();
        PesoInicialLb = pesoInicialLb;
        PesoDisponibleLb = pesoInicialLb;
        FechaEntradaUtc = fechaEntradaUtc;
        FechaVencimientoUtc = fechaVencimientoUtc;
        SuplidorId = suplidorId;
        CostoPorLibra = costoPorLibra;
    }

    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }
    public int? SuplidorId { get; private set; }
    public Suplidor? Suplidor { get; private set; }
    public decimal CostoPorLibra { get; private set; }
    public string Codigo { get; private set; }
    public decimal PesoInicialLb { get; private set; }
    public decimal PesoDisponibleLb { get; private set; }
    public DateTime FechaEntradaUtc { get; private set; }
    public DateTime? FechaVencimientoUtc { get; private set; }

    public bool EstaVencido(DateTime ahoraUtc) => FechaVencimientoUtc is not null && FechaVencimientoUtc < ahoraUtc;

    /// <summary>Descuenta peso del lote (base para FIFO, HU-19, y mermas, HU-06).</summary>
    public void Descontar(decimal pesoLb)
    {
        if (pesoLb <= 0) throw new DomainException("El peso a descontar debe ser mayor que cero.");
        if (pesoLb > PesoDisponibleLb) throw new DomainException("No hay suficiente peso disponible en el lote.");
        PesoDisponibleLb -= pesoLb;
    }

    /// <summary>
    /// Devuelve peso al lote (p. ej. al devolver una venta por delivery). Nunca supera el peso con el que entró el lote.
    /// </summary>
    public void Reponer(decimal pesoLb)
    {
        if (pesoLb <= 0) throw new DomainException("El peso a reponer debe ser mayor que cero.");
        if (PesoDisponibleLb + pesoLb > PesoInicialLb)
            throw new DomainException("No se puede reponer más peso del que entró en el lote.");
        PesoDisponibleLb += pesoLb;
    }
}
