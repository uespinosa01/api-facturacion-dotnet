using Facturacion.Domain.Productos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructure.Datos.Configuraciones;

internal sealed class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.Property(p => p.Clave).HasMaxLength(30).IsUnicode(false);
        builder.Property(p => p.Descripcion).HasMaxLength(500);
        builder.Property(p => p.TasaIva).HasConversion<byte>();
        builder.HasIndex(p => p.Clave).IsUnique();
    }
}
