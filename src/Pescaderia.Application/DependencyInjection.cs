using Microsoft.Extensions.DependencyInjection;
using Pescaderia.Application.Inventario;
using Pescaderia.Application.Listados;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reportes;
using Pescaderia.Application.Reservas;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Suplidores;
using Pescaderia.Application.Ventas;

namespace Pescaderia.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ProductoService>();
        services.AddScoped<AuthService>();
        services.AddScoped<SuplidorService>();
        services.AddScoped<EntradaMercanciaService>();
        services.AddScoped<InventarioService>();
        services.AddScoped<VentaService>();
        services.AddScoped<ReservaService>();
        services.AddScoped<CierreCajaService>();
        services.AddScoped<ReporteVentasService>();
        services.AddScoped<ListadosService>();
        services.AddScoped<PermisoService>();
        services.AddScoped<UsuarioAdminService>();
        services.AddScoped<AuditoriaService>();
        return services;
    }
}
