using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> b)
    {
        b.ToTable("Reservas");
        b.HasKey(x => x.Id);
        b.Property(x => x.ProductoNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.ClienteNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.ClienteTelefono).HasMaxLength(30);
        b.Property(x => x.PesoLb).HasPrecision(18, 3);
        b.Property(x => x.MotivoCancelacion).HasMaxLength(300);
        b.Property(x => x.CreadaPorNombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Estado).HasConversion<int>();
        b.Ignore(x => x.EstaActiva);
        b.Ignore(x => x.Numero);
        // Suma de lo reservado por producto (HU-21) y listados por estado.
        b.HasIndex(x => new { x.ProductoId, x.Estado });
    }
}
