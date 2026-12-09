using Pescaderia.Domain.Entities;

namespace Pescaderia.Application.Seguridad;

public sealed record PermisoDef(string Nombre, string Modulo, string Descripcion);

/// <summary>
/// Catálogo de permisos Modulo.Accion. Se usan con [Authorize(Policy = Permisos.X)]: las políticas se
/// crean al vuelo (ver PermisoPolicyProvider) y el administrador ajusta qué rol tiene cada una en /Roles.
/// </summary>
public static class Permisos
{
    public const string ProductosVer = "Productos.Ver";
    public const string ProductosCrear = "Productos.Crear";
    public const string ProductosEditar = "Productos.Editar";

    public const string SuplidoresVer = "Suplidores.Ver";
    public const string SuplidoresCrear = "Suplidores.Crear";
    public const string SuplidoresEditar = "Suplidores.Editar";
    public const string SuplidoresEliminar = "Suplidores.Eliminar";

    public const string InventarioVer = "Inventario.Ver";

    public const string EntradasVer = "Entradas.Ver";
    public const string EntradasCrear = "Entradas.Crear";

    public const string VentasVer = "Ventas.Ver";
    public const string VentasCrear = "Ventas.Crear";
    public const string VentasDevolver = "Ventas.Devolver";

    public const string ReservasVer = "Reservas.Ver";
    public const string ReservasCrear = "Reservas.Crear";
    public const string ReservasCancelar = "Reservas.Cancelar";

    public const string CajaVer = "Caja.Ver";

    public const string UsuariosVer = "Usuarios.Ver";
    public const string UsuariosCrear = "Usuarios.Crear";
    public const string UsuariosEditar = "Usuarios.Editar";

    public const string RolesVer = "Roles.Ver";
    public const string RolesEditar = "Roles.Editar";

    public const string AuditoriaVer = "Auditoria.Ver";

    public static readonly IReadOnlyList<PermisoDef> Catalogo = new List<PermisoDef>
    {
        new(ProductosVer, "Productos", "Ver productos, costos y precios"),
        new(ProductosCrear, "Productos", "Registrar productos"),
        new(ProductosEditar, "Productos", "Editar productos, precios y estado"),

        new(SuplidoresVer, "Suplidores", "Ver el directorio de suplidores"),
        new(SuplidoresCrear, "Suplidores", "Registrar suplidores"),
        new(SuplidoresEditar, "Suplidores", "Editar suplidores y su estado"),
        new(SuplidoresEliminar, "Suplidores", "Eliminar suplidores sin entradas de mercancía"),

        new(InventarioVer, "Inventario", "Ver el inventario disponible y las alertas de stock bajo"),

        new(EntradasVer, "Entradas", "Ver entradas de mercancía e inventario"),
        new(EntradasCrear, "Entradas", "Registrar entradas de mercancía"),

        new(VentasVer, "Ventas", "Ver el historial de ventas y los tickets"),
        new(VentasCrear, "Ventas", "Registrar ventas y calcular totales"),
        new(VentasDevolver, "Ventas", "Registrar devoluciones de ventas por delivery"),

        new(ReservasVer, "Reservas", "Ver las reservas de productos"),
        new(ReservasCrear, "Reservas", "Registrar reservas de productos"),
        new(ReservasCancelar, "Reservas", "Cancelar reservas con motivo"),

        new(CajaVer, "Caja", "Ver el cierre de caja y sus reportes"),

        new(UsuariosVer, "Usuarios", "Ver usuarios"),
        new(UsuariosCrear, "Usuarios", "Crear usuarios"),
        new(UsuariosEditar, "Usuarios", "Editar usuarios, estado y contraseñas"),

        new(RolesVer, "Roles", "Ver los permisos de cada rol"),
        new(RolesEditar, "Roles", "Cambiar los permisos de un rol"),

        new(AuditoriaVer, "Auditoría", "Consultar la bitácora de auditoría"),
    };

    /// <summary>
    /// Permisos que recibe cada rol la PRIMERA vez que se crea el permiso. Después, lo que el administrador
    /// cambie en /Roles se respeta (el arranque no vuelve a agregar lo que se quitó a propósito).
    /// </summary>
    public static IReadOnlyList<string> PorDefecto(Rol rol)
    {
        if (rol == Rol.Administrador) return Catalogo.Select(p => p.Nombre).ToList();
        if (rol == Rol.Cajero) return new List<string> { InventarioVer, VentasVer, VentasCrear, ReservasVer, ReservasCrear, ReservasCancelar };
        return new List<string>();
    }
}
