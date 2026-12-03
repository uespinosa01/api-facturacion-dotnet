/*
  Versión lenta del reporte "ventas por cliente y mes del primer trimestre de 2026".
  Es un patrón muy común en sistemas heredados:

  1. CONVERT sobre la columna Fecha: SQL Server no puede usar un índice sobre Fecha
     (el filtro no es "SARGable") y tiene que evaluar la función en cada renglón.
  2. Se agrupa por la fecha convertida a texto, que obliga a calcularla de nuevo.
*/
SELECT
    c.Id                               AS ClienteId,
    c.RazonSocial                      AS Cliente,
    LEFT(CONVERT(char(8), f.Fecha, 112), 6) AS Periodo,
    COUNT(*)                           AS Facturas,
    SUM(f.Subtotal)                    AS Subtotal,
    SUM(f.Iva)                         AS Iva,
    SUM(f.Total)                       AS Total
FROM dbo.Facturas AS f
JOIN dbo.Clientes AS c ON c.Id = f.ClienteId
WHERE CONVERT(char(8), f.Fecha, 112) BETWEEN '20260101' AND '20260331'
  AND f.Estado = 1
GROUP BY c.Id, c.RazonSocial, LEFT(CONVERT(char(8), f.Fecha, 112), 6)
ORDER BY Periodo, Cliente
OPTION (MAXDOP 1);
