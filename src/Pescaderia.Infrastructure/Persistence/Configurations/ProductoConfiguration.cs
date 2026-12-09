using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> b)
    {
        b.ToTable("Productos");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Categoria).IsRequired().HasMaxLength(60);
        b.Property(x => x.PrecioPorLibra).HasPrecision(18, 2);
        b.Property(x => x.CostoPorLibra).HasPrecision(18, 2);
        b.Property(x => x.PorcentajeGanancia).HasPrecision(9, 2);
        b.Property(x => x.StockMinimoLb).HasPrecision(18, 3);
        b.Property(x => x.Descripcion).HasMaxLength(300);
        b.HasIndex(x => x.Nombre);
    }
}
