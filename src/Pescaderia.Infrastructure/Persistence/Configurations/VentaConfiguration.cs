using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> b)
    {
        b.ToTable("Ventas");
        b.HasKey(x => x.Id);
        b.Property(x => x.CajeroNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Total).HasPrecision(18, 2);
        b.Property(x => x.Tipo).HasConversion<int>();
        b.Property(x => x.Estado).HasConversion<int>();
        b.Property(x => x.ClienteNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Observaciones).HasMaxLength(300);
        b.Property(x => x.DireccionEntrega).HasMaxLength(200);
        b.Property(x => x.MotivoDevolucion).HasMaxLength(300);
        b.Ignore(x => x.PuedeDevolverse);
        b.HasIndex(x => x.FechaUtc); // cierre de caja y reportes por fecha (HU-05)
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.VentaId).OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class VentaDetalleConfiguration : IEntityTypeConfiguration<VentaDetalle>
{
    public void Configure(EntityTypeBuilder<VentaDetalle> b)
    {
        b.ToTable("VentaDetalles");
        b.HasKey(x => x.Id);
        b.Property(x => x.ProductoNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.PesoLb).HasPrecision(18, 3);
        b.Property(x => x.PrecioPorLibra).HasPrecision(18, 2);
        b.Property(x => x.Subtotal).HasPrecision(18, 2);
        b.HasIndex(x => x.ProductoId);
    }
}

public class SalidaLoteConfiguration : IEntityTypeConfiguration<SalidaLote>
{
    public void Configure(EntityTypeBuilder<SalidaLote> b)
    {
        b.ToTable("SalidasLote");
        b.HasKey(x => x.Id);
        b.Property(x => x.LoteCodigo).IsRequired().HasMaxLength(40);
        b.Property(x => x.PesoLb).HasPrecision(18, 3);
        b.HasOne(x => x.Venta).WithMany().HasForeignKey(x => x.VentaId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Lote).WithMany().HasForeignKey(x => x.LoteId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.VentaId);
        b.HasIndex(x => x.LoteId); // trazabilidad hacia adelante: a qué ventas llegó cada lote (HU-27)
    }
}
