using System.Globalization;

namespace Pescaderia.Web.Servicios;

/// <summary>Nombres de días y meses en español para los títulos y gráficos (cae a la cultura invariante si el equipo no la tiene).</summary>
public static class FormatoFechas
{
    private static readonly CultureInfo Cultura = Resolver();

    private static CultureInfo Resolver()
    {
        try { return CultureInfo.GetCultureInfo("es-DO"); }
        catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
    }

    private static string Capitalizar(string texto) => texto.Length == 0 ? texto : char.ToUpper(texto[0]) + texto[1..];

    /// <summary>Ej. "Diciembre 2026".</summary>
    public static string Mes(DateOnly fecha) => Capitalizar(fecha.ToString("MMMM yyyy", Cultura));

    /// <summary>Ej. "Sábado 05/12/2026".</summary>
    public static string DiaLargo(DateOnly fecha) => Capitalizar(fecha.ToString("dddd dd/MM/yyyy", Cultura));

    /// <summary>Ej. "lun 30".</summary>
    public static string DiaCorto(DateOnly fecha) => fecha.ToString("ddd dd", Cultura);
}
