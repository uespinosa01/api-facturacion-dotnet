using Facturacion.Domain.Comun;
using Facturacion.Domain.Facturas;

namespace Facturacion.UnitTests;

public class FacturaEstadosTests
{
    private static readonly DateTime Ahora = new(2026, 12, 2, 18, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Una_factura_nueva_esta_en_borrador_sin_folio()
    {
        var factura = Datos.FacturaConUnaPartida();

        Assert.Equal(EstadoFactura.Borrador, factura.Estado);
        Assert.Null(factura.Serie);
        Assert.Null(factura.Folio);
    }

    [Fact]
    public void Emitir_asigna_serie_folio_y_fecha()
    {
        var factura = Datos.FacturaConUnaPartida();

        factura.Emitir("a", 15, Ahora);

        Assert.Equal(EstadoFactura.Emitida, factura.Estado);
        Assert.Equal("A", factura.Serie);
        Assert.Equal(15, factura.Folio);
        Assert.Equal(Ahora, factura.FechaEmision);
    }

    [Fact]
    public void No_se_emite_sin_partidas()
    {
        var factura = new Factura(Datos.Cliente(), new DateOnly(2026, 12, 1));

        Assert.Throws<ReglaDeNegocioException>(() => factura.Emitir("A", 1, Ahora));
    }

    [Fact]
    public void No_se_emite_dos_veces()
    {
        var factura = Datos.FacturaConUnaPartida();
        factura.Emitir("A", 1, Ahora);

        Assert.Throws<ReglaDeNegocioException>(() => factura.Emitir("A", 2, Ahora));
    }

    [Fact]
    public void Una_factura_emitida_no_se_puede_modificar()
    {
        var factura = Datos.FacturaConUnaPartida();
        factura.Emitir("A", 1, Ahora);
        var partida = factura.Partidas.Single();

        Assert.Throws<ReglaDeNegocioException>(() => factura.AgregarPartida(Datos.Producto(), 1));
        Assert.Throws<ReglaDeNegocioException>(() => factura.CambiarCantidad(partida, 3));
        Assert.Throws<ReglaDeNegocioException>(() => factura.QuitarPartida(partida));
        Assert.Throws<ReglaDeNegocioException>(() => factura.CambiarFecha(new DateOnly(2026, 12, 3)));
    }

    [Fact]
    public void Cancelar_requiere_factura_emitida()
    {
        var factura = Datos.FacturaConUnaPartida();

        Assert.Throws<ReglaDeNegocioException>(() => factura.Cancelar("Error en datos", Ahora));
    }

    [Fact]
    public void Cancelar_requiere_motivo()
    {
        var factura = Datos.FacturaConUnaPartida();
        factura.Emitir("A", 1, Ahora);

        Assert.Throws<ReglaDeNegocioException>(() => factura.Cancelar(" ", Ahora));
    }

    [Fact]
    public void Cancelar_conserva_serie_y_folio()
    {
        var factura = Datos.FacturaConUnaPartida();
        factura.Emitir("A", 7, Ahora);

        factura.Cancelar("Error en datos del cliente", Ahora.AddHours(1));

        Assert.Equal(EstadoFactura.Cancelada, factura.Estado);
        Assert.Equal(7, factura.Folio);
        Assert.Equal("Error en datos del cliente", factura.MotivoCancelacion);
    }

    [Fact]
    public void Una_factura_cancelada_no_se_vuelve_a_cancelar()
    {
        var factura = Datos.FacturaConUnaPartida();
        factura.Emitir("A", 1, Ahora);
        factura.Cancelar("Duplicada", Ahora);

        Assert.Throws<ReglaDeNegocioException>(() => factura.Cancelar("Otra vez", Ahora));
    }
}
