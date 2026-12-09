using Pescaderia.Application.Inventario;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;

namespace Pescaderia.Api.Contracts;

public sealed record UsuarioSesionDto(int Id, string NombreUsuario, string NombreCompleto, string Rol);

/// <summary>Respuesta del login: token + datos del usuario + permisos efectivos (para armar el menú del cliente).</summary>
public sealed record LoginRespuesta(string Token, DateTime ExpiraUtc, UsuarioSesionDto Usuario, IReadOnlyList<string> Permisos);

public sealed record CalculoPrecioDto(int ProductoId, decimal PesoLb, decimal Total);

/// <summary>Producto visible en el catálogo (HU-09): no incluye costo ni porcentaje de ganancia.</summary>
public sealed record CatalogoItemDto(int Id, string Nombre, string Categoria, decimal PrecioPorLibra, string? Descripcion = null);

public sealed record ExistenciaCategoriaDto(int ProductoId, string Producto, string Categoria, decimal PesoDisponibleLb);

public sealed record InventarioDto(string? Categoria, decimal TotalLibras, IReadOnlyList<ExistenciaCategoriaDto> Existencias);

public sealed record RolResumenDto(string Nombre, string Descripcion, int TotalPermisos, int TotalCatalogo, bool Bloqueado);

public sealed record PermisoRolDto(string Nombre, string Accion, string? Descripcion, bool Asignado);

public sealed record ModuloPermisosDto(string Modulo, IReadOnlyList<PermisoRolDto> Permisos);

public sealed record RolPermisosDto(string Rol, bool Bloqueado, IReadOnlyList<ModuloPermisosDto> Modulos);

public sealed record CambioPermisosDto(string Rol, IReadOnlyList<string> Agregados, IReadOnlyList<string> Quitados);

/// <summary>Tablero de inicio: el administrador ve el negocio completo; el cajero, solo sus ventas del día.</summary>
public sealed record DashboardDto(
    bool EsAdministrador,
    int VentasHoy,
    decimal IngresosHoy,
    decimal LibrasHoy,
    IReadOnlyList<TicketDto> UltimasVentas,
    int? ProductosRegistrados,
    decimal? LibrasEnInventario,
    int? ProductosSinExistencia,
    IReadOnlyList<CierreProductoDto>? TopProductos);
