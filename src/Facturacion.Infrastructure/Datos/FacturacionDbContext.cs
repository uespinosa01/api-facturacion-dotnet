using Facturacion.Domain.Clientes;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;
using Facturacion.Infrastructure.Folios;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Infrastructure.Datos;

public sealed class FacturacionDbContext(DbContextOptions<FacturacionDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<ControlFolio> ControlFolios => Set<ControlFolio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FacturacionDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Todos los importes se guardan con 2 decimales; cantidades con 4 (ver PartidaConfiguracion).
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }
}
