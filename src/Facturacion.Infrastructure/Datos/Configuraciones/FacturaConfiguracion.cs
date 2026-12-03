using Facturacion.Domain.Clientes;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructure.Datos.Configuraciones;

internal sealed class FacturaConfiguracion : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");
        builder.Property(f => f.Estado).HasConversion<byte>();
        builder.Property(f => f.Serie).HasMaxLength(10).IsUnicode(false);
        builder.Property(f => f.MotivoCancelacion).HasMaxLength(500);

        builder.HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(f => f.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(f => f.Partidas)
            .WithOne()
            .HasForeignKey(p => p.FacturaId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(f => f.Partidas).UsePropertyAccessMode(PropertyAccessMode.Field);

        // Una serie no puede repetir folio. Los borradores aún no tienen folio.
        builder.HasIndex(f => new { f.Serie, f.Folio })
            .IsUnique()
            .HasFilter("[Folio] IS NOT NULL");

        // Índice de cobertura del reporte de ventas (ver db/benchmark).
        builder.HasIndex(f => new { f.Estado, f.Fecha })
            .HasDatabaseName("IX_Facturas_Estado_Fecha")
            .IncludeProperties(f => new { f.ClienteId, f.Subtotal, f.Iva, f.Total });
    }
}

internal sealed class PartidaConfiguracion : IEntityTypeConfiguration<Partida>
{
    public void Configure(EntityTypeBuilder<Partida> builder)
    {
        builder.ToTable("Partidas");
        builder.Property(p => p.Descripcion).HasMaxLength(500);
        builder.Property(p => p.Cantidad).HasPrecision(18, 4);
        builder.Property(p => p.TasaIva).HasConversion<byte>();

        builder.HasOne<Producto>()
            .WithMany()
            .HasForeignKey(p => p.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
