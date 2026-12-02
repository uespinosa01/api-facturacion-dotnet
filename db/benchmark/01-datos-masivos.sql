/*
  Genera volumen para medir el reporte de ventas:
  2,000 clientes y 600,000 facturas repartidas en 3 años (2024-2026).
  Requiere la base creada por las migraciones (docker compose up).
  Tarda menos de un minuto.
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;  -- necesario por el índice filtrado (Serie, Folio)

IF (SELECT COUNT(*) FROM dbo.Facturas) >= 600000
BEGIN
    PRINT 'Los datos masivos ya existen.';
    RETURN;
END;

-- Tabla de números 1..600000 sin bucles
;WITH N AS (
    SELECT TOP (600000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b CROSS JOIN sys.all_objects c
)
SELECT n INTO #Numeros FROM N;

-- Clientes con RFC sintético válido: 3 letras + fecha + homoclave
INSERT INTO dbo.Clientes (Rfc, RazonSocial, RegimenFiscal, CodigoPostal, Correo, Activo)
SELECT
    CONCAT('BEN', FORMAT(n, '000000'), 'B', FORMAT(n % 100, '00')),
    CONCAT('Cliente de prueba ', n),
    '601',
    FORMAT(1000 + n % 90000, '00000'),
    NULL,
    1
FROM #Numeros
WHERE n <= 2000
  AND NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE Rfc LIKE 'BEN%');

DECLARE @primerCliente int = (SELECT MIN(Id) FROM dbo.Clientes WHERE Rfc LIKE 'BEN%');

-- Facturas: 85 % emitidas, 10 % canceladas, 5 % borradores
INSERT INTO dbo.Facturas (ClienteId, Fecha, Estado, Serie, Folio, Subtotal, Iva, Total,
                          FechaEmision, FechaCancelacion, MotivoCancelacion)
SELECT
    @primerCliente + (n * 7919) % 2000,
    DATEADD(DAY, (n * 104729) % 1096, '2024-01-01'),
    CASE WHEN n % 20 = 0 THEN 0 WHEN n % 10 = 0 THEN 2 ELSE 1 END,
    CASE WHEN n % 20 = 0 THEN NULL ELSE 'BEN' END,
    CASE WHEN n % 20 = 0 THEN NULL ELSE n END,
    s.Subtotal,
    ROUND(s.Subtotal * 0.16, 2),
    s.Subtotal + ROUND(s.Subtotal * 0.16, 2),
    CASE WHEN n % 20 = 0 THEN NULL ELSE SYSUTCDATETIME() END,
    CASE WHEN n % 10 = 0 AND n % 20 <> 0 THEN SYSUTCDATETIME() END,
    CASE WHEN n % 10 = 0 AND n % 20 <> 0 THEN 'Datos de prueba' END
FROM #Numeros
CROSS APPLY (SELECT CAST(100 + (n * 31) % 9900 AS decimal(18, 2)) AS Subtotal) s;

DROP TABLE #Numeros;

UPDATE STATISTICS dbo.Facturas WITH FULLSCAN;
UPDATE STATISTICS dbo.Clientes WITH FULLSCAN;

SELECT COUNT(*) AS Facturas FROM dbo.Facturas;
