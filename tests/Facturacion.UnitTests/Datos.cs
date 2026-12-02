using Facturacion.Domain.Clientes;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;

namespace Facturacion.UnitTests;

internal static class Datos
{
    public static Cliente Cliente() =>
        new("EKU9003173C9", "Escuela Kemper Urgate", "601", "42501", "contacto@ejemplo.mx");

    public static Producto Producto(decimal precio = 100m, TasaIva tasa = TasaIva.General16) =>
        new("SERV-01", "Servicio de soporte", precio, tasa);

    public static Factura FacturaConUnaPartida()
    {
        var factura = new Factura(Cliente(), new DateOnly(2026, 12, 1));
        factura.AgregarPartida(Producto(), 2);
        return factura;
    }
}
