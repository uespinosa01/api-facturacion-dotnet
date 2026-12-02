namespace Facturacion.IntegrationTests;

// Copias mínimas de las respuestas: las pruebas verifican el contrato JSON, no los tipos internos.
public sealed record ClienteDto(int Id, string Rfc, string RazonSocial);
public sealed record ProductoDto(int Id, string Clave, decimal PrecioUnitario);
public sealed record PartidaDto(int Id, int ProductoId, decimal Cantidad, decimal Importe, decimal Iva);
public sealed record FacturaDto(
    int Id, int ClienteId, string Estado, string? Serie, int? Folio,
    decimal Subtotal, decimal Iva, decimal Total, string? MotivoCancelacion, List<PartidaDto> Partidas);
public sealed record ErrorDto(int Status, string Title, string? Detail);
public sealed record VentaDto(int ClienteId, string Cliente, int Anio, int Mes, int Facturas, decimal Total);
public sealed record PaginaDto<T>(List<T> Elementos, int NumeroPagina, int TamanoPagina, int Total);
