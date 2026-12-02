using Facturacion.Domain.Comun;
using Facturacion.Domain.Productos;

namespace Facturacion.UnitTests;

public class ProductoTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Rechaza_precio_no_positivo(decimal precio) =>
        Assert.Throws<ReglaDeNegocioException>(() => new Producto("A1", "Producto", precio, TasaIva.General16));

    [Fact]
    public void Rechaza_tasa_no_definida() =>
        Assert.Throws<ReglaDeNegocioException>(() => new Producto("A1", "Producto", 10m, (TasaIva)5));

    [Fact]
    public void Redondea_el_precio_a_dos_decimales()
    {
        var producto = new Producto("a1", "Producto", 10.005m, TasaIva.General16);

        Assert.Equal(10.01m, producto.PrecioUnitario);
        Assert.Equal("A1", producto.Clave);
    }
}
