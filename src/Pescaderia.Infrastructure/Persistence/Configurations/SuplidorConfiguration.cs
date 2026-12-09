using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Infrastructure.Persistence.Configurations;

public class SuplidorConfiguration : IEntityTypeConfiguration<Suplidor>
{
    public void Configure(EntityTypeBuilder<Suplidor> b)
    {
        b.ToTable("Suplidores");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Telefono).HasMaxLength(30);
        b.Property(x => x.Correo).HasMaxLength(120);
        b.Property(x => x.Direccion).HasMaxLength(200);
        b.HasIndex(x => x.Nombre).IsUnique();
    }
}
