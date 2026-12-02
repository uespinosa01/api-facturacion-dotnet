using Facturacion.Domain.Comun;
using Facturacion.Domain.Productos;

namespace Facturacion.Domain.Facturas;

/// <summary>
/// Renglón de una factura. Copia descripción, precio y tasa del producto al momento de agregarlo,
/// para que un cambio posterior en el catálogo no altere facturas existentes.
/// </summary>
public sealed class Partida : Entidad
{
    public int FacturaId { get; private set; }
    public int ProductoId { get; private set; }
    public string Descripcion { get; private set; } = null!;
    public decimal Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public TasaIva TasaIva { get; private set; }
    public decimal Importe { get; private set; }
    public decimal Iva { get; private set; }

    private Partida() { }

    internal Partida(Producto producto, decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaDeNegocioException("La cantidad debe ser mayor que cero.");
        if (!producto.Activo)
            throw new ReglaDeNegocioException($"El producto {producto.Clave} está dado de baja.");

        ProductoId = producto.Id;
        Descripcion = producto.Descripcion;
        PrecioUnitario = producto.PrecioUnitario;
        TasaIva = producto.TasaIva;
        Cantidad = cantidad;
        Recalcular();
    }

    internal void CambiarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaDeNegocioException("La cantidad debe ser mayor que cero.");
        Cantidad = cantidad;
        Recalcular();
    }

    private void Recalcular()
    {
        Importe = Dinero.Redondear(Cantidad * PrecioUnitario);
        Iva = Dinero.Redondear(Importe * TasaIva.ComoFactor());
    }
}
