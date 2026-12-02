using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructure.Folios;

internal sealed class ControlFolioConfiguracion : IEntityTypeConfiguration<ControlFolio>
{
    public void Configure(EntityTypeBuilder<ControlFolio> builder)
    {
        builder.ToTable("ControlFolios");
        builder.HasKey(c => c.Serie);
        builder.Property(c => c.Serie).HasMaxLength(10).IsUnicode(false);
    }
}
