using System.Net;

namespace Facturacion.IntegrationTests;

/// <summary>Crea datos únicos por prueba para que puedan correr juntas sobre la misma base.</summary>
internal sealed class Datos(HttpClient http)
{
    private static int _contador;

    public static string RfcUnico()
    {
        var n = Interlocked.Increment(ref _contador);
        var letras = new string([(char)('A' + n % 26), (char)('A' + n / 26 % 26), (char)('A' + n / 676 % 26)]);
        return $"{letras}{900101 + n % 90000:D6}X{n % 100:D2}";
    }

    public static string ClaveUnica(string prefijo) => $"{prefijo}-{Guid.NewGuid():N}"[..20].ToUpperInvariant();

    public async Task<ClienteDto> ClienteAsync(string razonSocial = "Cliente de prueba")
    {
        var r = await http.EnviarAsync("/api/clientes", new
        {
            rfc = RfcUnico(), razonSocial, regimenFiscal = "601", codigoPostal = "01000",
        });
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        return await r.LeerAsync<ClienteDto>();
    }

    public async Task<ProductoDto> ProductoAsync(decimal precio, string tasa = "General16")
    {
        var r = await http.EnviarAsync("/api/productos", new
        {
            clave = ClaveUnica("P"), descripcion = "Producto de prueba", precioUnitario = precio, tasaIva = tasa,
        });
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        return await r.LeerAsync<ProductoDto>();
    }

    public async Task<FacturaDto> BorradorAsync(int clienteId, string fecha, params (int productoId, decimal cantidad)[] partidas)
    {
        var r = await http.EnviarAsync("/api/facturas", new
        {
            clienteId, fecha,
            partidas = partidas.Select(p => new { p.productoId, p.cantidad }),
        });
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        return await r.LeerAsync<FacturaDto>();
    }

    public async Task<FacturaDto> EmitirAsync(int facturaId, string serie)
    {
        var r = await http.EnviarAsync($"/api/facturas/{facturaId}/emitir", new { serie });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        return await r.LeerAsync<FacturaDto>();
    }

    public static string SerieUnica() => Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
}
