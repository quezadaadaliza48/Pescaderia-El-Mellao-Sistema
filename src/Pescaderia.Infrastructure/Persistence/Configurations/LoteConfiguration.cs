using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence.Configurations;

public class LoteConfiguration : IEntityTypeConfiguration<Lote>
{
    public void Configure(EntityTypeBuilder<Lote> b)
    {
        b.ToTable("Lotes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Codigo).IsRequired().HasMaxLength(40);
        b.Property(x => x.PesoInicialLb).HasPrecision(18, 3);
        b.Property(x => x.PesoDisponibleLb).HasPrecision(18, 3);
        b.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.CostoPorLibra).HasPrecision(18, 2);
        b.HasOne(x => x.Suplidor).WithMany().HasForeignKey(x => x.SuplidorId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.Codigo).IsUnique();
        // Índice pensado para la salida FIFO (HU-19): lote más antiguo primero por producto.
        b.HasIndex(x => new { x.ProductoId, x.FechaEntradaUtc });
    }
}
