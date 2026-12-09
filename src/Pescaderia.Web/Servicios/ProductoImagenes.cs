using Pescaderia.Domain.Common;

namespace Pescaderia.Web.Servicios;

/// <summary>
/// Imágenes del catálogo de productos. Cada foto se guarda como wwwroot/img/productos/{id}.jpg|png|webp, así que no
/// hace falta tocar la base de datos: los productos, las entradas y las ventas existentes quedan exactamente como están.
/// </summary>
public sealed class ProductoImagenes
{
    public const long TamanoMaximoBytes = 3 * 1024 * 1024;

    private static readonly string[] Extensiones = { ".jpg", ".png", ".webp" };

    private readonly string _carpeta;

    public ProductoImagenes(IWebHostEnvironment entorno)
    {
        var raiz = entorno.WebRootPath ?? Path.Combine(entorno.ContentRootPath, "wwwroot");
        _carpeta = Path.Combine(raiz, "img", "productos");
    }

    /// <summary>Dirección de la imagen del producto (con versión para refrescar la caché) o null si no tiene.</summary>
    public string? Url(int productoId)
    {
        foreach (var extension in Extensiones)
        {
            var archivo = Path.Combine(_carpeta, productoId + extension);
            if (File.Exists(archivo))
                return $"/img/productos/{productoId}{extension}?v={File.GetLastWriteTimeUtc(archivo).Ticks}";
        }
        return null;
    }

    /// <summary>Guarda (o reemplaza) la imagen del producto. Solo acepta JPG, PNG o WEBP de hasta 3 MB.</summary>
    public async Task GuardarAsync(int productoId, IFormFile archivo, CancellationToken ct = default)
    {
        if (archivo is null || archivo.Length == 0) throw new DomainException("Seleccione una imagen.");
        if (archivo.Length > TamanoMaximoBytes) throw new DomainException("La imagen no puede pasar de 3 MB.");

        using var memoria = new MemoryStream();
        await archivo.CopyToAsync(memoria, ct);
        var bytes = memoria.ToArray();

        var extension = DetectarExtension(bytes)
            ?? throw new DomainException("La imagen debe ser JPG, PNG o WEBP.");

        Directory.CreateDirectory(_carpeta);
        Eliminar(productoId);
        await File.WriteAllBytesAsync(Path.Combine(_carpeta, productoId + extension), bytes, ct);
    }

    /// <summary>Quita la imagen del producto, si la tiene.</summary>
    public void Eliminar(int productoId)
    {
        foreach (var extension in Extensiones)
        {
            var archivo = Path.Combine(_carpeta, productoId + extension);
            if (File.Exists(archivo)) File.Delete(archivo);
        }
    }

    /// <summary>Reconoce el tipo real de la imagen por sus primeros bytes (no por el nombre que trae el archivo).</summary>
    private static string? DetectarExtension(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b.Length >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
            && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return ".webp";
        return null;
    }
}
