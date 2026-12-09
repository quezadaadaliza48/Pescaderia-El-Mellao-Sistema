using System.Xml.Linq;

namespace Pescaderia.Tests;

/// <summary>Valida el Escenario 2 de HU-00: dependencias entre capas de la Arquitectura Limpia.</summary>
public class ArquitecturaTests
{
    private static readonly string Raiz = BuscarRaiz();

    private static string BuscarRaiz()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !dir.GetFiles("*.sln").Any()) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("No se encontró la raíz de la solución (.sln).");
    }

    private static string[] Referencias(string proyecto)
    {
        var ruta = Path.Combine(Raiz, "src", proyecto, proyecto + ".csproj");
        return XDocument.Load(ruta)
            .Descendants("ProjectReference")
            .Select(e => Path.GetFileNameWithoutExtension(((string)e.Attribute("Include")!).Replace('\\', '/')))
            .OrderBy(x => x)
            .ToArray();
    }

    [Fact]
    public void Domain_NoDependeDeNingunaCapa()
        => Assert.Empty(Referencias("Pescaderia.Domain"));

    [Fact]
    public void Application_DependeSoloDeDomain()
        => Assert.Equal(new[] { "Pescaderia.Domain" }, Referencias("Pescaderia.Application"));

    [Fact]
    public void Infrastructure_DependeDeApplication()
        => Assert.Equal(new[] { "Pescaderia.Application" }, Referencias("Pescaderia.Infrastructure"));

    [Fact]
    public void Web_DependeDeApplicationEInfrastructure()
        => Assert.Equal(new[] { "Pescaderia.Application", "Pescaderia.Infrastructure" }, Referencias("Pescaderia.Web"));

    [Fact]
    public void Api_DependeDeApplicationEInfrastructure()
        => Assert.Equal(new[] { "Pescaderia.Application", "Pescaderia.Infrastructure" }, Referencias("Pescaderia.Api"));
}
