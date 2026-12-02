using Facturacion.Domain.Comun;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;

namespace Facturacion.UnitTests;

public class FacturaTotalesTests
{
    [Fact]
    public void Calcula_subtotal_iva_y_total_con_tasas_mezcladas()
    {
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));

        factura.AgregarPartida(Datos.Producto(100m, TasaIva.General16), 3);  // 300 + 48
        factura.AgregarPartida(Datos.Producto(50m, TasaIva.Frontera8), 2);   // 100 + 8
        factura.AgregarPartida(Datos.Producto(80m, TasaIva.Exento), 1);      //  80 + 0

        Assert.Equal(480m, factura.Subtotal);
        Assert.Equal(56m, factura.Iva);
        Assert.Equal(536m, factura.Total);
    }

    [Fact]
    public void Redondea_el_iva_por_partida()
    {
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));

        // 0.33 * 16 % = 0.0528, se redondea a 0.05 en cada partida.
        factura.AgregarPartida(Datos.Producto(0.33m), 1);
        factura.AgregarPartida(Datos.Producto(0.33m), 1);

        Assert.Equal(0.66m, factura.Subtotal);
        Assert.Equal(0.10m, factura.Iva);
        Assert.Equal(0.76m, factura.Total);
    }

    [Fact]
    public void Cambiar_cantidad_recalcula_totales()
    {
        var factura = Datos.FacturaConUnaPartida();
        var partida = factura.Partidas.Single();

        factura.CambiarCantidad(partida, 5);

        Assert.Equal(500m, factura.Subtotal);
        Assert.Equal(580m, factura.Total);
    }

    [Fact]
    public void Quitar_partida_recalcula_totales()
    {
        var factura = Datos.FacturaConUnaPartida();

        factura.QuitarPartida(factura.Partidas.Single());

        Assert.Empty(factura.Partidas);
        Assert.Equal(0m, factura.Total);
    }

    [Fact]
    public void La_partida_conserva_el_precio_aunque_cambie_el_catalogo()
    {
        var producto = Datos.Producto(100m);
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));
        factura.AgregarPartida(producto, 1);

        producto.Actualizar(producto.Clave, producto.Descripcion, 999m, TasaIva.General16);

        Assert.Equal(100m, factura.Partidas.Single().PrecioUnitario);
        Assert.Equal(116m, factura.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Rechaza_cantidad_no_positiva(decimal cantidad)
    {
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));

        Assert.Throws<ReglaDeNegocioException>(() => factura.AgregarPartida(Datos.Producto(), cantidad));
    }

    [Fact]
    public void Rechaza_producto_dado_de_baja()
    {
        var producto = Datos.Producto();
        producto.DarDeBaja();
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));

        Assert.Throws<ReglaDeNegocioException>(() => factura.AgregarPartida(producto, 1));
    }

    [Fact]
    public void Rechaza_cliente_dado_de_baja()
    {
        var cliente = Datos.Cliente();
        cliente.DarDeBaja();

        Assert.Throws<ReglaDeNegocioException>(() => new Factura(cliente, new DateOnly(2026, 12, 1)));
    }

    [Fact]
    public void Rechaza_partida_de_otra_factura()
    {
        var factura = Datos.FacturaConUnaPartida();
        var otra = Datos.FacturaConUnaPartida();

        Assert.Throws<ReglaDeNegocioException>(() => factura.QuitarPartida(otra.Partidas.Single()));
    }
}
