using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Reservas;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Escriba su usuario.")]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba su contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Mantiene la sesión abierta 7 días en lugar de cerrarla al terminar la visita.</summary>
    [Display(Name = "Recordar mi sesión")]
    public bool RecordarSesion { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ProductoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(60)]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El costo es obligatorio.")]
    [Range(0.01, 1000000, ErrorMessage = "El costo debe ser mayor que cero.")]
    [Display(Name = "Costo por libra (RD$)")]
    public decimal? CostoPorLibra { get; set; }

    [Required(ErrorMessage = "El porcentaje es obligatorio.")]
    [Range(0, 1000, ErrorMessage = "El porcentaje debe estar entre 0 y 1000.")]
    [Display(Name = "Porcentaje de ganancia (%)")]
    public decimal? PorcentajeGanancia { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock mínimo debe estar entre 0 y 100000.")]
    [Display(Name = "Stock mínimo (lb)")]
    public decimal? StockMinimoLb { get; set; }

    [StringLength(300, ErrorMessage = "La descripción no puede pasar de 300 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    /// <summary>Categorías ya usadas (más las habituales) para sugerirlas al escribir.</summary>
    public IReadOnlyList<string> CategoriasSugeridas { get; set; } = Array.Empty<string>();

    /// <summary>Foto del producto para el catálogo (JPG, PNG o WEBP, hasta 3 MB). Es opcional.</summary>
    [Display(Name = "Imagen del producto")]
    public IFormFile? Imagen { get; set; }

    /// <summary>Quita la imagen actual del producto.</summary>
    [Display(Name = "Quitar la imagen actual")]
    public bool QuitarImagen { get; set; }

    /// <summary>Dirección de la imagen actual, si el producto ya tiene una (solo para mostrarla en el formulario).</summary>
    public string? ImagenActualUrl { get; set; }
}

public class SuplidorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [StringLength(200)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }
}

public class EntradaFormViewModel
{
    [Required(ErrorMessage = "Seleccione el producto.")]
    [Display(Name = "Producto")]
    public int? ProductoId { get; set; }

    [Required(ErrorMessage = "Seleccione el suplidor.")]
    [Display(Name = "Suplidor")]
    public int? SuplidorId { get; set; }

    [Required(ErrorMessage = "El peso es obligatorio.")]
    [Range(0.001, 100000, ErrorMessage = "El peso debe ser mayor que cero.")]
    [Display(Name = "Peso recibido (lb)")]
    public decimal? PesoLb { get; set; }

    [Required(ErrorMessage = "El costo es obligatorio.")]
    [Range(0.01, 1000000, ErrorMessage = "El costo debe ser mayor que cero.")]
    [Display(Name = "Costo por libra (RD$)")]
    public decimal? CostoPorLibra { get; set; }

    public List<SelectListItem> Productos { get; set; } = new();
    public List<SelectListItem> Suplidores { get; set; } = new();
}

public class EntradasIndexViewModel
{
    public Pagina<EntradaDto> Entradas { get; set; } = Pagina<EntradaDto>.Vacia();
    public IReadOnlyList<ExistenciaDto> Existencias { get; set; } = Array.Empty<ExistenciaDto>();
    public string? Texto { get; set; }
}

public class LineaVentaViewModel
{
    public int? ProductoId { get; set; }
    public decimal? PesoLb { get; set; }
}

public class VentaFormViewModel
{
    /// <summary>Compra física (mostrador, sin devolución) o delivery (con dirección y devolución posible).</summary>
    public TipoVenta Tipo { get; set; } = TipoVenta.Fisica;

    [StringLength(200, ErrorMessage = "La dirección no puede pasar de 200 caracteres.")]
    [Display(Name = "Dirección de entrega")]
    public string? DireccionEntrega { get; set; }

    /// <summary>Nombre del cliente que sale en la factura. Es obligatorio: sin él no se puede terminar la factura.</summary>
    [Required(ErrorMessage = "Escriba el nombre del cliente: sin él no se puede terminar la factura.")]
    [StringLength(120, ErrorMessage = "El nombre del cliente no puede pasar de 120 caracteres.")]
    [Display(Name = "Cliente")]
    public string? Cliente { get; set; }

    [StringLength(300, ErrorMessage = "Las observaciones no pueden pasar de 300 caracteres.")]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public List<LineaVentaViewModel> Lineas { get; set; } = new() { new LineaVentaViewModel() };
    public IReadOnlyList<ProductoDto> Productos { get; set; } = Array.Empty<ProductoDto>();

    /// <summary>Libras en existencia por producto, para avisar al cajero antes de vender de más.</summary>
    public IReadOnlyDictionary<int, decimal> Existencias { get; set; } = new Dictionary<int, decimal>();
}

/// <summary>Listado genérico con búsqueda y paginación (productos, suplidores...).</summary>
public class ListadoViewModel<T>
{
    public Pagina<T> Pagina { get; set; } = Pagina<T>.Vacia();
    public string? Texto { get; set; }
}

public class VentasListadoViewModel
{
    public Pagina<VentaResumenDto> Pagina { get; set; } = Pagina<VentaResumenDto>.Vacia();
    public string? Texto { get; set; }
    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
    public decimal TotalIngresos { get; set; }
    public decimal TotalLibras { get; set; }

    /// <summary>Período del historial: diario, semanal (lunes a domingo) o mensual.</summary>
    public PeriodoReporte Periodo { get; set; } = PeriodoReporte.Diario;

    /// <summary>Día de referencia que define el período mostrado.</summary>
    public DateOnly Fecha { get; set; }
    public DateOnly Anterior { get; set; }
    public DateOnly Siguiente { get; set; }
    public string Etiqueta { get; set; } = string.Empty;

    /// <summary>Datos para los gráficos: ventas por hora, por día y por producto del período.</summary>
    public ReporteVentasDto? Reporte { get; set; }
}

/// <summary>Pantalla de devoluciones: ventas por delivery por devolver y devueltas (con su motivo).</summary>
public class DevolucionesViewModel
{
    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
    public IReadOnlyList<TicketDto> PorDevolver { get; set; } = Array.Empty<TicketDto>();
    public IReadOnlyList<TicketDto> Devueltas { get; set; } = Array.Empty<TicketDto>();
}

/// <summary>Datos que necesita el control de paginación (conserva los filtros al cambiar de página).</summary>
public class PaginacionViewModel
{
    public string Accion { get; init; } = "Index";
    public string Controlador { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string?> Filtros { get; init; } = new Dictionary<string, string?>();
    public int PaginaActual { get; init; } = 1;
    public int TotalPaginas { get; init; } = 1;
    public int Desde { get; init; }
    public int Hasta { get; init; }
    public int Total { get; init; }

    public static PaginacionViewModel De<T>(Pagina<T> pagina, string accion, string controlador,
        IReadOnlyDictionary<string, string?>? filtros = null)
        => new()
        {
            Accion = accion,
            Controlador = controlador,
            Filtros = filtros ?? new Dictionary<string, string?>(),
            PaginaActual = pagina.PaginaActual,
            TotalPaginas = pagina.TotalPaginas,
            Desde = pagina.Desde,
            Hasta = pagina.Hasta,
            Total = pagina.TotalRegistros
        };
}

public class DashboardViewModel
{
    public bool EsAdministrador { get; set; }
    public string Saludo { get; set; } = string.Empty;
    public int VentasHoy { get; set; }
    public decimal IngresosHoy { get; set; }
    public decimal LibrasHoy { get; set; }
    public int ProductosRegistrados { get; set; }
    public decimal LibrasEnInventario { get; set; }
    public int ProductosSinExistencia { get; set; }
    public IReadOnlyList<TicketDto> UltimasVentas { get; set; } = Array.Empty<TicketDto>();
    public IReadOnlyList<CierreProductoDto> TopProductos { get; set; } = Array.Empty<CierreProductoDto>();

    /// <summary>Productos agotados o por debajo de su stock mínimo (HU-11); vacío si el usuario no ve el inventario.</summary>
    public IReadOnlyList<InventarioItemDto> Alertas { get; set; } = Array.Empty<InventarioItemDto>();
    public bool PuedeVerInventario { get; set; }
}

/// <summary>Pantalla de inventario: tarjetas de resumen, filtros y una fila por producto (HU-04, HU-11).</summary>
public class InventarioViewModel
{
    public IReadOnlyList<InventarioItemDto> Items { get; set; } = Array.Empty<InventarioItemDto>();
    public ResumenInventarioDto Resumen { get; set; } = new(0, 0, 0, 0, 0, 0);
    public IReadOnlyList<string> Categorias { get; set; } = Array.Empty<string>();
    public string? Texto { get; set; }
    public string? Categoria { get; set; }
    public NivelStock? Nivel { get; set; }
    public bool PuedeEditarMinimo { get; set; }
}

public class UsuarioFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(60)]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione el rol.")]
    public string Rol { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [Display(Name = "Contraseña")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmarPassword { get; set; }

    public IReadOnlyList<string> RolesDisponibles { get; set; } = Array.Empty<string>();
}

public class UsuarioPasswordViewModel
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [Display(Name = "Nueva contraseña")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmarPassword { get; set; }
}

public class RolResumenViewModel
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int TotalPermisos { get; set; }
    public int TotalCatalogo { get; set; }
    public bool Bloqueado { get; set; }
}

public class PermisoItemViewModel
{
    public string Nombre { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Marcado { get; set; }
}

public class ModuloPermisosViewModel
{
    public string Modulo { get; set; } = string.Empty;
    public List<PermisoItemViewModel> Permisos { get; set; } = new();
}

public class RolPermisosViewModel
{
    public string Rol { get; set; } = string.Empty;
    public bool Bloqueado { get; set; }
    public List<ModuloPermisosViewModel> Modulos { get; set; } = new();
}

public class AuditoriaListadoViewModel
{
    public Pagina<AuditLogDto> Pagina { get; set; } = Pagina<AuditLogDto>.Vacia(25);
    public string? Texto { get; set; }
    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
}

public class ReservaFormViewModel
{
    [Required(ErrorMessage = "Seleccione el producto.")]
    [Display(Name = "Producto")]
    public int? ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Cliente")]
    public string Cliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio: escríbalo con los 10 dígitos, sin guiones.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = ReservaReglas.MensajeTelefono)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El peso es obligatorio.")]
    [Range(0.001, 100000, ErrorMessage = "El peso debe ser mayor que cero.")]
    [Display(Name = "Peso a reservar (lb)")]
    public decimal? PesoLb { get; set; }

    [Required(ErrorMessage = "La fecha de retiro es obligatoria.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha y hora de retiro")]
    public DateTime? FechaRetiro { get; set; }

    /// <summary>Existencia, reservado y disponible por producto, para orientar al cajero.</summary>
    public IReadOnlyList<DisponibilidadDto> Disponibilidad { get; set; } = Array.Empty<DisponibilidadDto>();
}

public class ReservasListadoViewModel
{
    public IReadOnlyList<ReservaDto> Reservas { get; set; } = Array.Empty<ReservaDto>();

    /// <summary>Filtro por estado: vacío = todas, "Activa", "Cancelada" o "Completada".</summary>
    public string? Estado { get; set; }
}
