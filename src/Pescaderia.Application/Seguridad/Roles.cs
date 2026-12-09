namespace Pescaderia.Application.Seguridad;

/// <summary>Nombres de rol usados en las reclamaciones (claims) y en [Authorize] (HU-10).</summary>
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Cajero = "Cajero";
    public const string AdministradorOCajero = Administrador + "," + Cajero;
}
