/*
  Índice de cobertura para el reporte: busca por Estado y rango de Fecha,
  e incluye las columnas que se suman para no volver a la tabla.
  Es el mismo índice que crea la migración IndiceReporteVentas.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Facturas_Estado_Fecha')
    CREATE INDEX IX_Facturas_Estado_Fecha
        ON dbo.Facturas (Estado, Fecha)
        INCLUDE (ClienteId, Subtotal, Iva, Total);
