using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>Producto vendido por peso (HU-02, HU-03, HU-09).</summary>
public class Producto : EntidadBase
{
    private Producto()
    {
        Nombre = string.Empty;
        Categoria = string.Empty;
    }

    public Producto(string nombre, string categoria, decimal precioPorLibra)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new DomainException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(categoria)) throw new DomainException("La categoría es obligatoria.");
        ValidarPrecio(precioPorLibra);

        Nombre = nombre.Trim();
        Categoria = categoria.Trim();
        PrecioPorLibra = precioPorLibra;
    }

    public string Nombre { get; private set; }
    public string Categoria { get; private set; }
    public decimal PrecioPorLibra { get; private set; }

    /// <summary>Un producto inactivo no se puede vender ni recibir como mercancía.</summary>
    public bool Activo { get; private set; } = true;

    /// <summary>Existencia mínima (en libras) bajo la cual el sistema avisa que se está acabando (HU-11). 0 = sin alerta.</summary>
    public decimal StockMinimoLb { get; private set; }

    /// <summary>Descripción para el catálogo digital (HU-09).</summary>
    public string? Descripcion { get; private set; }

    /// <summary>Define el stock mínimo; no admite valores negativos.</summary>
    public void ActualizarStockMinimo(decimal stockMinimoLb)
    {
        if (stockMinimoLb < 0) throw new DomainException("El stock mínimo no puede ser negativo.");
        StockMinimoLb = Math.Round(stockMinimoLb, 3);
    }

    public void ActualizarDescripcion(string? descripcion)
        => Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();

    public void Activar() => Activo = true;

    public void Desactivar() => Activo = false;

    /// <summary>Cambia el nombre y la categoría con las mismas reglas que al crear el producto.</summary>
    public void ActualizarDatos(string nombre, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new DomainException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(categoria)) throw new DomainException("La categoría es obligatoria.");

        Nombre = nombre.Trim();
        Categoria = categoria.Trim();
    }

    /// <summary>Costo pagado al suplidor por libra (base del precio de venta, HU-03).</summary>
    public decimal CostoPorLibra { get; private set; }

    /// <summary>Porcentaje de ganancia aplicado sobre el costo (HU-03).</summary>
    public decimal PorcentajeGanancia { get; private set; }

    /// <summary>Precio de venta = costo x (1 + porcentaje/100), redondeado a 2 decimales.</summary>
    public static decimal CalcularPrecioVenta(decimal costoPorLibra, decimal porcentajeGanancia)
        => Math.Round(costoPorLibra * (1 + porcentajeGanancia / 100m), 2, MidpointRounding.AwayFromZero);

    /// <summary>Actualiza costo y porcentaje y recalcula el precio fijo de venta (HU-03).</summary>
    public void ActualizarPrecioPorCosto(decimal costoPorLibra, decimal porcentajeGanancia)
    {
        if (costoPorLibra <= 0) throw new DomainException("El costo por libra debe ser mayor que cero.");
        if (porcentajeGanancia < 0) throw new DomainException("El porcentaje de ganancia no puede ser negativo.");

        CostoPorLibra = costoPorLibra;
        PorcentajeGanancia = porcentajeGanancia;
        PrecioPorLibra = CalcularPrecioVenta(costoPorLibra, porcentajeGanancia);
    }

    public void ActualizarPrecio(decimal nuevoPrecioPorLibra)
    {
        ValidarPrecio(nuevoPrecioPorLibra);
        PrecioPorLibra = nuevoPrecioPorLibra;
    }

    /// <summary>Precio total = precio por libra x peso real (HU-02).</summary>
    public decimal CalcularPrecio(decimal pesoLb)
    {
        if (pesoLb <= 0) throw new DomainException("El peso debe ser mayor que cero.");
        return Math.Round(PrecioPorLibra * pesoLb, 2, MidpointRounding.AwayFromZero);
    }

    private static void ValidarPrecio(decimal precio)
    {
        if (precio <= 0) throw new DomainException("El precio debe ser mayor que cero.");
    }
}
