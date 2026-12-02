/*
  Versión optimizada del mismo reporte. Mismo resultado, distinta forma:

  1. Filtro por rango sobre la columna sin funciones (>= inicio y < día siguiente al fin):
     el índice IX_Facturas_Estado_Fecha permite ir directo a las filas del trimestre.
  2. Primero se agrega sobre Facturas (el índice ya trae todo lo necesario)
     y después se une con Clientes, con muchos menos renglones.
*/
DECLARE @desde date = '2026-01-01', @hasta date = '2026-03-31';

WITH Ventas AS (
    SELECT
        f.ClienteId,
        DATEFROMPARTS(YEAR(f.Fecha), MONTH(f.Fecha), 1) AS Mes,
        COUNT(*)        AS Facturas,
        SUM(f.Subtotal) AS Subtotal,
        SUM(f.Iva)      AS Iva,
        SUM(f.Total)    AS Total
    FROM dbo.Facturas AS f
    WHERE f.Estado = 1
      AND f.Fecha >= @desde
      AND f.Fecha <  DATEADD(DAY, 1, @hasta)
    GROUP BY f.ClienteId, DATEFROMPARTS(YEAR(f.Fecha), MONTH(f.Fecha), 1)
)
SELECT
    v.ClienteId,
    c.RazonSocial               AS Cliente,
    FORMAT(v.Mes, 'yyyyMM')     AS Periodo,
    v.Facturas, v.Subtotal, v.Iva, v.Total
FROM Ventas AS v
JOIN dbo.Clientes AS c ON c.Id = v.ClienteId
ORDER BY Periodo, Cliente
OPTION (MAXDOP 1, RECOMPILE);
