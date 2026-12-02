using Facturacion.Domain.Clientes;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;
using Facturacion.Infrastructure.Folios;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Infrastructure.Datos;

/// <summary>Carga un catálogo pequeño y algunas facturas para explorar la API. Solo si la base está vacía.</summary>
public static class DatosDeEjemplo
{
    public static async Task CargarAsync(FacturacionDbContext db, IGeneradorFolios folios, CancellationToken ct = default)
    {
        if (await db.Clientes.AnyAsync(ct))
            return;

        Cliente[] clientes =
        [
            new("EKU9003173C9", "Escuela Kemper Urgate", "601", "42501", "compras@ejemplo.mx"),
            new("ABC010101AB1", "Abarrotes del Centro", "626", "06000"),
            new("LOG150320QX5", "Logística del Bajío", "601", "37000", "pagos@ejemplo.mx"),
            new("CLI2001018K4", "Clínica Santa Fe", "603", "01210"),
            new("PEGJ850615H23", "Juan Pérez García", "612", "64000"),
        ];
        Producto[] productos =
        [
            new("SOP-HORA", "Hora de soporte técnico", 450m, TasaIva.General16),
            new("LIC-MENSUAL", "Licencia mensual del sistema", 1200m, TasaIva.General16),
            new("CAP-CURSO", "Curso de capacitación", 3500m, TasaIva.General16),
            new("ENV-FRONT", "Envío en zona fronteriza", 180m, TasaIva.Frontera8),
            new("LIB-MANUAL", "Manual impreso", 320m, TasaIva.Exento),
        ];
        db.Clientes.AddRange(clientes);
        db.Productos.AddRange(productos);
        await db.SaveChangesAsync(ct);

        // Con reintentos de conexión activos, la transacción debe ir dentro de la estrategia de ejecución.
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            var aleatorio = new Random(2026);
            var inicio = new DateOnly(2026, 1, 1);
            await using var transaccion = await db.Database.BeginTransactionAsync(ct);
            for (var i = 0; i < 30; i++)
            {
                var factura = new Factura(clientes[aleatorio.Next(clientes.Length)], inicio.AddDays(aleatorio.Next(330)));
                foreach (var producto in productos.OrderBy(_ => aleatorio.Next()).Take(aleatorio.Next(1, 4)))
                    factura.AgregarPartida(producto, aleatorio.Next(1, 6));

                db.Facturas.Add(factura);
                if (i % 5 != 4) // una de cada cinco se queda en borrador
                    factura.Emitir("A", await folios.SiguienteAsync("A", ct), DateTime.UtcNow);
            }
            await db.SaveChangesAsync(ct);
            await transaccion.CommitAsync(ct);
        });
    }
}
