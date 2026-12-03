using Facturacion.Infrastructure.Datos;
using Facturacion.Infrastructure.Folios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Facturacion.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, string cadenaConexion)
    {
        services.AddDbContext<FacturacionDbContext>(options =>
            options.UseSqlServer(cadenaConexion, sql => sql.EnableRetryOnFailure()));
        services.AddScoped<IGeneradorFolios, GeneradorFolios>();
        return services;
    }
}
