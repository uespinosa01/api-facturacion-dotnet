using Facturacion.Api.Contratos;
using Facturacion.Domain.Comun;
using Facturacion.Domain.Facturas;
using Facturacion.Infrastructure.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Api.Controllers;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public sealed class ReportesController(FacturacionDbContext db) : ControllerBase
{
    /// <summary>
    /// Ventas emitidas por cliente y por mes en un rango de fechas (ambas incluidas).
    /// Las facturas canceladas no cuentan.
    /// </summary>
    [HttpGet("ventas")]
    public async Task<IReadOnlyList<VentaMensualCliente>> Ventas(
        [FromQuery] DateOnly desde, [FromQuery] DateOnly hasta, CancellationToken ct)
    {
        if (hasta < desde)
            throw new ReglaDeNegocioException("La fecha final no puede ser anterior a la inicial.");
        if (hasta.DayNumber - desde.DayNumber > 366 * 3)
            throw new ReglaDeNegocioException("El rango máximo del reporte es de 3 años.");

        return await db.Facturas.AsNoTracking()
            .Where(f => f.Estado == EstadoFactura.Emitida && f.Fecha >= desde && f.Fecha <= hasta)
            .Join(db.Clientes, f => f.ClienteId, c => c.Id, (f, c) => new
            {
                f.ClienteId,
                c.RazonSocial,
                Anio = f.Fecha.Year,
                Mes = f.Fecha.Month,
                f.Subtotal,
                f.Iva,
                f.Total,
            })
            .GroupBy(x => new { x.ClienteId, x.RazonSocial, x.Anio, x.Mes })
            .OrderBy(g => g.Key.Anio).ThenBy(g => g.Key.Mes).ThenBy(g => g.Key.RazonSocial)
            .Select(g => new VentaMensualCliente(
                g.Key.ClienteId,
                g.Key.RazonSocial,
                g.Key.Anio,
                g.Key.Mes,
                g.Count(),
                g.Sum(x => x.Subtotal),
                g.Sum(x => x.Iva),
                g.Sum(x => x.Total)))
            .ToListAsync(ct);
    }
}
