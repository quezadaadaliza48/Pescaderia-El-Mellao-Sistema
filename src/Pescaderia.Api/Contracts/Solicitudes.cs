using System.ComponentModel.DataAnnotations;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Api.Contracts;

// Cuerpos de las peticiones. Las reglas de negocio (pesos > 0, nombres únicos...) las valida el dominio;
// aquí solo se exigen los campos obligatorios para devolver 400 con un mensaje claro.

public sealed class LoginSolicitud
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}

public sealed class ProductoSolicitud
{
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    public string Categoria { get; set; } = string.Empty;

    /// <summary>Costo pagado al suplidor por libra (RD$).</summary>
    public decimal CostoPorLibra { get; set; }

    /// <summary>Porcentaje de ganancia sobre el costo. Precio = costo x (1 + porcentaje/100).</summary>
    public decimal PorcentajeGanancia { get; set; }

    /// <summary>Existencia mínima en libras; por debajo de ella el inventario muestra alerta (HU-11). Si se omite al editar, se conserva.</summary>
    public decimal? StockMinimoLb { get; set; }

    /// <summary>Descripción para el catálogo (HU-09). Si se omite al editar, se conserva.</summary>
    public string? Descripcion { get; set; }
}

public sealed class EstadoSolicitud
{
    public bool Activo { get; set; }
}

public sealed class SuplidorSolicitud
{
    [Required(ErrorMessage = "El nombre del suplidor es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
}

public sealed class EntradaSolicitud
{
    public int ProductoId { get; set; }
    public int SuplidorId { get; set; }
    public decimal PesoLb { get; set; }
    public decimal CostoPorLibra { get; set; }
}

public sealed class LineaVentaItem
{
    public int ProductoId { get; set; }
    public decimal PesoLb { get; set; }
}

public sealed class VentaSolicitud
{
    /// <summary>Fisica (por defecto, sin devolución) o Delivery (admite devolución y exige dirección de entrega).</summary>
    public TipoVenta Tipo { get; set; } = TipoVenta.Fisica;

    /// <summary>Obligatoria cuando Tipo = Delivery.</summary>
    public string? DireccionEntrega { get; set; }

    /// <summary>Nombre del cliente que sale en la factura. Es obligatorio: sin él no se puede terminar la factura.</summary>
    [Required(ErrorMessage = "El nombre del cliente es obligatorio para terminar la factura.")]
    public string? Cliente { get; set; }

    /// <summary>Observaciones del servicio al cliente (HU-12).</summary>
    public string? Observaciones { get; set; }

    [Required(ErrorMessage = "La venta debe incluir al menos un producto.")]
    [MinLength(1, ErrorMessage = "La venta debe incluir al menos un producto.")]
    public List<LineaVentaItem> Lineas { get; set; } = new();
}

public sealed class DevolucionSolicitud
{
    [Required(ErrorMessage = "El motivo de la devolución es obligatorio.")]
    public string Motivo { get; set; } = string.Empty;
}

public sealed class ReservaSolicitud
{
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    public string Cliente { get; set; } = string.Empty;

    /// <summary>Exactamente 10 dígitos, sin guiones (ejemplo: 8095551234).</summary>
    [Required(ErrorMessage = "El teléfono es obligatorio: escríbalo con los 10 dígitos, sin guiones.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = Pescaderia.Application.Reservas.ReservaReglas.MensajeTelefono)]
    public string? Telefono { get; set; }

    public decimal PesoLb { get; set; }

    /// <summary>
    /// Fecha y hora de retiro (ISO 8601). Sin zona horaria se toma como hora local del servidor.
    /// Debe caer entre las 8:00 a. m. y las 6:00 p. m.
    /// </summary>
    public DateTime FechaRetiro { get; set; }
}

public sealed class CancelacionReservaSolicitud
{
    [Required(ErrorMessage = "El motivo de la cancelación es obligatorio.")]
    public string Motivo { get; set; } = string.Empty;
}

public sealed class UsuarioCrearSolicitud
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Administrador o Cajero.</summary>
    [Required(ErrorMessage = "El rol es obligatorio.")]
    public string Rol { get; set; } = string.Empty;
}

public sealed class UsuarioEditarSolicitud
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El rol es obligatorio.")]
    public string Rol { get; set; } = string.Empty;
}

public sealed class PasswordSolicitud
{
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}

public sealed class PermisosRolSolicitud
{
    /// <summary>Nombres exactos (Modulo.Accion) que debe tener el rol; lo que no se envíe se quita.</summary>
    public List<string> Permisos { get; set; } = new();
}
