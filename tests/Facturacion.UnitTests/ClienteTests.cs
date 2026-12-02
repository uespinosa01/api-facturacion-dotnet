using Facturacion.Domain.Clientes;
using Facturacion.Domain.Comun;

namespace Facturacion.UnitTests;

public class ClienteTests
{
    [Theory]
    [InlineData("EKU9003173C9")]   // persona moral
    [InlineData("GOMA800101AB1")]  // persona física
    [InlineData("  eku9003173c9 ")] // se normaliza a mayúsculas y sin espacios
    public void Acepta_rfc_valido(string rfc)
    {
        var cliente = new Cliente(rfc, "Cliente", "601", "01000");

        Assert.Equal(rfc.Trim().ToUpperInvariant(), cliente.Rfc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("EKU900317-3C9")]
    [InlineData("1234567890123")]
    public void Rechaza_rfc_invalido(string rfc)
    {
        var ex = Assert.Throws<ReglaDeNegocioException>(() => new Cliente(rfc, "Cliente", "601", "01000"));
        Assert.Contains("RFC", ex.Message);
    }

    [Fact]
    public void Rechaza_codigo_postal_invalido() =>
        Assert.Throws<ReglaDeNegocioException>(() => new Cliente("EKU9003173C9", "Cliente", "601", "1234"));

    [Fact]
    public void Correo_vacio_se_guarda_como_nulo()
    {
        var cliente = new Cliente("EKU9003173C9", "Cliente", "601", "01000", "   ");

        Assert.Null(cliente.Correo);
    }

    [Fact]
    public void Dar_de_baja_lo_marca_inactivo()
    {
        var cliente = Datos.Cliente();

        cliente.DarDeBaja();

        Assert.False(cliente.Activo);
    }
}
