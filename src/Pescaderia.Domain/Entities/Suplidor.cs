using Pescaderia.Domain.Common;

namespace Pescaderia.Domain.Entities;

/// <summary>Suplidor (proveedor) de pescados y mariscos (HU-14).</summary>
public class Suplidor : EntidadBase
{
    private Suplidor() => Nombre = string.Empty;

    public Suplidor(string nombre, string? telefono, string? correo, string? direccion)
    {
        Validar(nombre, correo);

        Nombre = nombre.Trim();
        Telefono = Limpiar(telefono);
        Correo = Limpiar(correo);
        Direccion = Limpiar(direccion);
    }

    public string Nombre { get; private set; }
    public string? Telefono { get; private set; }
    public string? Correo { get; private set; }
    public string? Direccion { get; private set; }

    /// <summary>Un suplidor inactivo no aparece al registrar nuevas entradas de mercancía.</summary>
    public bool Activo { get; private set; } = true;

    public void Activar() => Activo = true;

    public void Desactivar() => Activo = false;

    /// <summary>Actualiza los datos de contacto aplicando las mismas reglas que al crear (HU-14).</summary>
    public void Actualizar(string nombre, string? telefono, string? correo, string? direccion)
    {
        Validar(nombre, correo);

        Nombre = nombre.Trim();
        Telefono = Limpiar(telefono);
        Correo = Limpiar(correo);
        Direccion = Limpiar(direccion);
    }

    private static void Validar(string nombre, string? correo)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new DomainException("El nombre del suplidor es obligatorio.");
        if (!string.IsNullOrWhiteSpace(correo) && !correo.Contains('@'))
            throw new DomainException("El correo del suplidor no es válido.");
    }

    private static string? Limpiar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
