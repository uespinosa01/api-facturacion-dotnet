using Facturacion.Infrastructure.Datos;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Infrastructure.Folios;

public interface IGeneradorFolios
{
    /// <summary>
    /// Reserva el siguiente folio de la serie. Debe llamarse dentro de una transacción:
    /// si la transacción se revierte, el folio no se consume.
    /// </summary>
    Task<int> SiguienteAsync(string serie, CancellationToken ct);
}

public sealed class GeneradorFolios(FacturacionDbContext db) : IGeneradorFolios
{
    public async Task<int> SiguienteAsync(string serie, CancellationToken ct)
    {
        if (db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("El folio debe reservarse dentro de una transacción.");

        serie = serie.Trim().ToUpperInvariant();

        // Una sola sentencia atómica: HOLDLOCK evita que dos emisiones simultáneas
        // lean el mismo valor o inserten la misma serie a la vez.
        var folios = await db.Database.SqlQuery<int>($"""
            MERGE ControlFolios WITH (HOLDLOCK) AS destino
            USING (SELECT {serie} AS Serie) AS origen
               ON destino.Serie = origen.Serie
            WHEN MATCHED THEN
                UPDATE SET UltimoFolio = destino.UltimoFolio + 1
            WHEN NOT MATCHED THEN
                INSERT (Serie, UltimoFolio) VALUES (origen.Serie, 1)
            OUTPUT inserted.UltimoFolio AS Value;
            """).ToListAsync(ct);

        return folios.Single();
    }
}
