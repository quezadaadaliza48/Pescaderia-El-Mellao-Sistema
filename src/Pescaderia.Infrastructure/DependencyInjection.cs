using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pescaderia.Application.Abstractions;
using Pescaderia.Infrastructure.Persistence;
using Pescaderia.Infrastructure.Repositorios;
using Pescaderia.Infrastructure.Seguridad;

namespace Pescaderia.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'DefaultConnection'.");

        // La auditoría necesita saber quién opera; la capa Web reemplaza este valor por el usuario de la sesión.
        services.TryAddSingleton<IUsuarioActual, UsuarioSistema>();
        services.AddSingleton<AuditoriaInterceptor>();

        // Pool de DbContext + reintentos ante fallos transitorios de SQL Server + auditoría automática.
        services.AddDbContextPool<AppDbContext>((sp, o) =>
        {
            o.UseSqlServer(cs, sql => sql.EnableRetryOnFailure());
            o.AddInterceptors(sp.GetRequiredService<AuditoriaInterceptor>());
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<ISuplidorRepositorio, SuplidorRepositorio>();
        services.AddScoped<ILoteRepositorio, LoteRepositorio>();
        services.AddScoped<IVentaRepositorio, VentaRepositorio>();
        services.AddScoped<IReservaRepositorio, ReservaRepositorio>();
        services.AddScoped<IListadosRepositorio, ListadosRepositorio>();
        services.AddScoped<IPermisoRepositorio, PermisoRepositorio>();
        services.AddScoped<IAuditoriaRepositorio, AuditoriaRepositorio>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        return services;
    }
}
