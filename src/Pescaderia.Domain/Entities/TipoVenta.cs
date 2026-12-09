namespace Pescaderia.Domain.Entities;

/// <summary>
/// Cómo se entrega la compra. Solo las ventas por <see cref="Delivery"/> admiten devolución;
/// una compra <see cref="Fisica"/> (en el mostrador) no tiene devolución.
/// </summary>
public enum TipoVenta
{
    Fisica = 1,
    Delivery = 2
}

/// <summary>Estado de una venta: completada o devuelta (solo posible en ventas por delivery).</summary>
public enum EstadoVenta
{
    Completada = 1,
    Devuelta = 2
}

/// <summary>Estado de una reserva de producto (HU-21, HU-22): activa, cancelada o completada (el cliente ya retiró).</summary>
public enum EstadoReserva
{
    Activa = 1,
    Cancelada = 2,
    Completada = 3
}
