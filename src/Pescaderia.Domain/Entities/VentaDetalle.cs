using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>Línea de una venta: producto, peso, precio por libra y subtotal (HU-02, HU-08).</summary>
public class VentaDetalle : EntidadBase
{
    private VentaDetalle() => ProductoNombre = string.Empty;

    internal VentaDetalle(int productoId, string productoNombre, decimal pesoLb, decimal precioPorLibra, decimal subtotal)
    {
        ProductoId = productoId;
        ProductoNombre = productoNombre;
        PesoLb = pesoLb;
        PrecioPorLibra = precioPorLibra;
        Subtotal = subtotal;
    }

    public int VentaId { get; private set; }
    public int ProductoId { get; private set; }
    /// <summary>Se guarda el nombre y el precio vigentes al momento de la venta para que el ticket no cambie después.</summary>
    public string ProductoNombre { get; private set; }
    public decimal PesoLb { get; private set; }
    public decimal PrecioPorLibra { get; private set; }
    public decimal Subtotal { get; private set; }
}
