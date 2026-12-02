using Facturacion.Domain.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Facturacion.Infrastructure.Datos.Configuraciones;

internal sealed class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.Property(c => c.Rfc).HasMaxLength(13).IsUnicode(false);
        builder.Property(c => c.RazonSocial).HasMaxLength(300);
        builder.Property(c => c.RegimenFiscal).HasMaxLength(3).IsUnicode(false).IsFixedLength();
        builder.Property(c => c.CodigoPostal).HasMaxLength(5).IsUnicode(false).IsFixedLength();
        builder.Property(c => c.Correo).HasMaxLength(254);
        builder.HasIndex(c => c.Rfc).IsUnique();
    }
}
