using System.ComponentModel.DataAnnotations;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;

namespace Facturacion.Api.Contratos;

public sealed record PartidaSolicitud(int ProductoId, decimal Cantidad);

public sealed record CrearFacturaSolicitud(
    int ClienteId,
    DateOnly Fecha,
    [Required, MinLength(1)] IReadOnlyList<PartidaSolicitud> Partidas);

public sealed record ActualizarFacturaSolicitud(
    DateOnly Fecha,
    [Required, MinLength(1)] IReadOnlyList<PartidaSolicitud> Partidas);

public sealed record EmitirFacturaSolicitud([MaxLength(10)] string? Serie);

public sealed record CancelarFacturaSolicitud([Required, MaxLength(500)] string Motivo);

public sealed record PartidaRespuesta(
    int Id, int ProductoId, string Descripcion, decimal Cantidad, decimal PrecioUnitario,
    TasaIva TasaIva, decimal Importe, decimal Iva);

public sealed record FacturaRespuesta(
    int Id, int ClienteId, DateOnly Fecha, EstadoFactura Estado, string? Serie, int? Folio,
    decimal Subtotal, decimal Iva, decimal Total,
    DateTime? FechaEmision, DateTime? FechaCancelacion, string? MotivoCancelacion,
    IReadOnlyList<PartidaRespuesta> Partidas)
{
    public static FacturaRespuesta Desde(Factura f) => new(
        f.Id, f.ClienteId, f.Fecha, f.Estado, f.Serie, f.Folio, f.Subtotal, f.Iva, f.Total,
        f.FechaEmision, f.FechaCancelacion, f.MotivoCancelacion,
        f.Partidas.Select(p => new PartidaRespuesta(
            p.Id, p.ProductoId, p.Descripcion, p.Cantidad, p.PrecioUnitario, p.TasaIva, p.Importe, p.Iva)).ToList());
}

public sealed record FacturaResumen(
    int Id, int ClienteId, string Cliente, DateOnly Fecha, EstadoFactura Estado,
    string? Serie, int? Folio, decimal Total);

public sealed record Pagina<T>(IReadOnlyList<T> Elementos, int NumeroPagina, int TamanoPagina, int Total);
