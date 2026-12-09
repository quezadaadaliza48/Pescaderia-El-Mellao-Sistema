using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>
/// Peso que una venta sacó de un lote concreto (salida FIFO, HU-19). Permite saber de qué lote salió cada libra
/// vendida (trazabilidad hacia adelante, HU-27) y devolver el peso al lote correcto si la venta se devuelve.
/// </summary>
public class SalidaLote : EntidadBase
{
    private SalidaLote() => LoteCodigo = string.Empty;

    public SalidaLote(Venta venta, Lote lote, decimal pesoLb)
    {
        if (venta is null) throw new DomainException("La salida debe pertenecer a una venta.");
        if (lote is null) throw new DomainException("La salida debe salir de un lote.");
        if (pesoLb <= 0) throw new DomainException("El peso de la salida debe ser mayor que cero.");

        Venta = venta;
        Lote = lote;
        LoteId = lote.Id;
        ProductoId = lote.ProductoId;
        LoteCodigo = lote.Codigo;
        PesoLb = pesoLb;
    }

    public int VentaId { get; private set; }
    public Venta? Venta { get; private set; }
    public int LoteId { get; private set; }
    public Lote? Lote { get; private set; }
    public int ProductoId { get; private set; }
    public string LoteCodigo { get; private set; }
    public decimal PesoLb { get; private set; }
}
