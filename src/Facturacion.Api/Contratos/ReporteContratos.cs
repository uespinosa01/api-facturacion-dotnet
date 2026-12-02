namespace Facturacion.Api.Contratos;

public sealed record VentaMensualCliente(
    int ClienteId, string Cliente, int Anio, int Mes, int Facturas, decimal Subtotal, decimal Iva, decimal Total);
