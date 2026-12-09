using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>
/// Reserva de producto para un cliente (HU-21). Mientras está activa, su peso se descuenta de lo disponible
/// para reservar; al cancelarla con motivo (HU-22) ese peso vuelve a estar disponible y el registro se conserva.
/// </summary>
public class Reserva : EntidadBase
{
    private Reserva()
    {
        ProductoNombre = string.Empty;
        ClienteNombre = string.Empty;
        CreadaPorNombre = string.Empty;
    }

    public Reserva(int productoId, string productoNombre, string clienteNombre, string? clienteTelefono,
        decimal pesoLb, DateTime fechaRetiroUtc, int creadaPorId, string creadaPorNombre)
    {
        if (productoId <= 0) throw new DomainException("La reserva debe ser de un producto.");
        if (string.IsNullOrWhiteSpace(productoNombre)) throw new DomainException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(clienteNombre)) throw new DomainException("El nombre del cliente es obligatorio.");
        if (pesoLb <= 0) throw new DomainException("El peso a reservar debe ser mayor que cero.");
        if (creadaPorId <= 0) throw new DomainException("La reserva debe tener un usuario responsable.");
        if (string.IsNullOrWhiteSpace(creadaPorNombre)) throw new DomainException("El nombre del usuario es obligatorio.");

        ProductoId = productoId;
        ProductoNombre = productoNombre.Trim();
        ClienteNombre = clienteNombre.Trim();
        ClienteTelefono = string.IsNullOrWhiteSpace(clienteTelefono) ? null : clienteTelefono.Trim();
        PesoLb = pesoLb;
        FechaRetiroUtc = fechaRetiroUtc;
        CreadaPorId = creadaPorId;
        CreadaPorNombre = creadaPorNombre.Trim();
        Estado = EstadoReserva.Activa;
    }

    public int ProductoId { get; private set; }
    /// <summary>Se guarda el nombre vigente al reservar para que el registro no cambie si luego se renombra el producto.</summary>
    public string ProductoNombre { get; private set; }
    public string ClienteNombre { get; private set; }
    public string? ClienteTelefono { get; private set; }
    public decimal PesoLb { get; private set; }
    public DateTime FechaRetiroUtc { get; private set; }
    public EstadoReserva Estado { get; private set; } = EstadoReserva.Activa;
    public string? MotivoCancelacion { get; private set; }
    public DateTime? CanceladaUtc { get; private set; }
    public int CreadaPorId { get; private set; }
    public string CreadaPorNombre { get; private set; }

    public bool EstaActiva => Estado == EstadoReserva.Activa;

    public bool EstaCompletada => Estado == EstadoReserva.Completada;

    /// <summary>Número visible de la reserva (ej. R-000003).</summary>
    public string Numero => FormatearNumero(Id);

    public static string FormatearNumero(int id) => $"R-{id:D6}";

    /// <summary>Cancela la reserva (HU-22): exige motivo, solo aplica a reservas activas y libera el peso reservado.</summary>
    public void Cancelar(string motivo, DateTime ahoraUtc)
    {
        if (Estado == EstadoReserva.Cancelada) throw new DomainException("La reserva ya está cancelada.");
        if (Estado == EstadoReserva.Completada) throw new DomainException("No se puede cancelar una reserva completada.");
        if (string.IsNullOrWhiteSpace(motivo)) throw new DomainException("El motivo de la cancelación es obligatorio.");

        Estado = EstadoReserva.Cancelada;
        MotivoCancelacion = motivo.Trim();
        CanceladaUtc = ahoraUtc;
    }

    /// <summary>
    /// Marca la reserva como completada: el cliente ya retiró su producto. Solo aplica a reservas activas;
    /// al dejar de estar activa su peso deja de contar como reservado.
    /// </summary>
    public void Completar(DateTime ahoraUtc)
    {
        if (Estado == EstadoReserva.Cancelada) throw new DomainException("No se puede completar una reserva cancelada.");
        if (Estado == EstadoReserva.Completada) throw new DomainException("La reserva ya fue completada.");

        Estado = EstadoReserva.Completada;
    }
}
