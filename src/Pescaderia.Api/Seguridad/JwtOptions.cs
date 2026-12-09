namespace Pescaderia.Api.Seguridad;

/// <summary>Sección "Jwt" de appsettings. En producción la clave se define con user-secrets o variables de entorno.</summary>
public sealed class JwtOptions
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Pescaderia.Api";
    public string Audience { get; set; } = "Pescaderia.Clientes";
    public int ExpiraMinutos { get; set; } = 60;
}
