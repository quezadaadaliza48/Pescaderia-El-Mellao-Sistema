using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Seguridad;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence;

/// <summary>Crea/actualiza la base de datos en SQL Server y carga los datos iniciales (usuarios y, en desarrollo, productos de ejemplo).</summary>
public static class DbInitializer
{
    public static async Task InicializarAsync(IServiceProvider services, IConfiguration config, bool esDesarrollo)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        // Si el proyecto ya tiene migraciones (Add-Migration) se aplican; si no, se crea el esquema directamente.
        if (db.Database.GetMigrations().Any()) await db.Database.MigrateAsync();
        else
        {
            await db.Database.EnsureCreatedAsync();
            // Bases creadas antes del Lote 2: agrega las columnas y tablas nuevas (no hace nada si ya existen).
            await ActualizacionEsquema.AplicarAsync(db);
        }

        // Rescate (solo Desarrollo): con "Seed:RestablecerPasswords": true se vuelven a dejar admin y cajero con su
        // contraseña inicial, activos, desbloqueados y con su rol. Útil si se olvidó la clave o la cuenta quedó bloqueada.
        var restablecer = esDesarrollo && bool.TryParse(config["Seed:RestablecerPasswords"], out var r) && r;

        if (!await db.Usuarios.AnyAsync())
        {
            var passAdmin = config["Seed:AdminPassword"] ?? "Admin123!";
            var passCajero = config["Seed:CajeroPassword"] ?? "Cajero123!";
            db.Usuarios.Add(new Usuario("admin", "Administrador", hasher.Hash(passAdmin), Rol.Administrador));
            db.Usuarios.Add(new Usuario("cajero", "Cajero", hasher.Hash(passCajero), Rol.Cajero));
        }
        else if (restablecer)
        {
            await RestablecerUsuariosInicialesAsync(db, hasher, config);
        }

        if (esDesarrollo && !await db.Productos.AnyAsync())
        {
            // Datos de ejemplo (RD$ por libra) solo para probar el sistema en desarrollo.
            foreach (var (nombre, categoria, costo, porcentaje, minimo) in new[]
            {
                ("Pargo", "Pescado", 120m, 40m, 20m),
                ("Mero", "Pescado", 150m, 40m, 15m),
                ("Camarón", "Mariscos", 280m, 35m, 10m),
                ("Langosta", "Mariscos", 450m, 30m, 5m),
            })
            {
                var p = new Producto(nombre, categoria, Producto.CalcularPrecioVenta(costo, porcentaje));
                p.ActualizarPrecioPorCosto(costo, porcentaje);
                p.ActualizarStockMinimo(minimo);
                db.Productos.Add(p);
            }
        }

        await db.SaveChangesAsync();
        await SembrarPermisosAsync(db);
    }

    private static async Task RestablecerUsuariosInicialesAsync(AppDbContext db, IPasswordHasher hasher, IConfiguration config)
    {
        var iniciales = new[]
        {
            (Login: "admin", Nombre: "Administrador", RolInicial: Rol.Administrador, Clave: config["Seed:AdminPassword"] ?? "Admin123!"),
            (Login: "cajero", Nombre: "Cajero", RolInicial: Rol.Cajero, Clave: config["Seed:CajeroPassword"] ?? "Cajero123!")
        };

        foreach (var inicial in iniciales)
        {
            var existente = await db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == inicial.Login);
            if (existente is null)
            {
                db.Usuarios.Add(new Usuario(inicial.Login, inicial.Nombre, hasher.Hash(inicial.Clave), inicial.RolInicial));
                continue;
            }

            existente.CambiarPasswordHash(hasher.Hash(inicial.Clave));
            existente.Actualizar(existente.NombreCompleto, inicial.RolInicial);
            existente.Activar();
            existente.Desbloquear();
        }
    }

    /// <summary>
    /// Crea los permisos del catálogo que aún no existen y, solo para esos permisos nuevos, aplica la asignación
    /// por defecto de cada rol. Así un permiso que el administrador quitó a propósito no se vuelve a agregar al reiniciar.
    /// </summary>
    private static async Task SembrarPermisosAsync(AppDbContext db)
    {
        var existentes = await db.Permisos.Select(p => p.Nombre).ToListAsync();
        var nuevos = Permisos.Catalogo
            .Where(c => !existentes.Contains(c.Nombre, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (nuevos.Count == 0) return;

        db.Permisos.AddRange(nuevos.Select(c => new Permiso(c.Nombre, c.Modulo, c.Descripcion)));
        await db.SaveChangesAsync();

        var ids = await db.Permisos.ToDictionaryAsync(p => p.Nombre, p => p.Id, StringComparer.OrdinalIgnoreCase);
        var nombresNuevos = nuevos.Select(n => n.Nombre).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var rol in Enum.GetValues<Rol>())
        {
            foreach (var nombre in Permisos.PorDefecto(rol).Where(n => nombresNuevos.Contains(n)))
                db.RolPermisos.Add(new RolPermiso(rol, ids[nombre]));
        }

        await db.SaveChangesAsync();
    }
}
