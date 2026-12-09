using Pescaderia.Application.Abstractions;
using Pescaderia.Application.Productos;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Tests;

public class ProductoServiceTests
{
    private sealed class RepoFalso : IProductoRepositorio, IUnitOfWork
    {
        public List<Producto> Datos { get; } = new();
        public int Guardados { get; private set; }

        public Task<IReadOnlyList<Producto>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Producto>>(Datos.ToList());
        public Task<Producto?> ObtenerAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Datos.FirstOrDefault(p => p.Id == id));
        public Task AgregarAsync(Producto producto, CancellationToken ct = default)
        {
            Datos.Add(producto);
            return Task.CompletedTask;
        }
        public void Actualizar(Producto producto) { }
        public void Eliminar(Producto producto) => Datos.Remove(producto);
        public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        {
            Guardados++;
            return Task.FromResult(1);
        }
    }

    [Fact]
    public async Task Crear_PersisteYDevuelveDto()
    {
        var repo = new RepoFalso();
        var service = new ProductoService(repo, repo);

        var dto = await service.CrearAsync("Langosta", "Mariscos", 650m);

        Assert.Equal("Langosta", dto.Nombre);
        Assert.Single(repo.Datos);
        Assert.Equal(1, repo.Guardados);
    }

    [Fact]
    public async Task CalcularPrecio_ProductoInexistente_LanzaKeyNotFound()
    {
        var repo = new RepoFalso();
        var service = new ProductoService(repo, repo);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CalcularPrecioAsync(99, 2m));
    }
}
