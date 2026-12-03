using System.Net;
using System.Net.Http.Json;

namespace Facturacion.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public sealed class ReportesTests(ApiFixture api)
{
    private readonly HttpClient _http = api.Cliente;
    private readonly Datos _datos = new(api.Cliente);

    [Fact]
    public async Task Suma_solo_facturas_emitidas_del_rango_agrupadas_por_mes()
    {
        var cliente = await _datos.ClienteAsync("Cliente del reporte");
        var producto = await _datos.ProductoAsync(100m);
        var serie = Datos.SerieUnica();

        var enero1 = await _datos.BorradorAsync(cliente.Id, "2025-01-10", (producto.Id, 1));
        var enero2 = await _datos.BorradorAsync(cliente.Id, "2025-01-20", (producto.Id, 2));
        var febrero = await _datos.BorradorAsync(cliente.Id, "2025-02-05", (producto.Id, 1));
        var cancelada = await _datos.BorradorAsync(cliente.Id, "2025-01-15", (producto.Id, 5));
        await _datos.BorradorAsync(cliente.Id, "2025-01-25", (producto.Id, 7)); // borrador: no cuenta
        var fueraDeRango = await _datos.BorradorAsync(cliente.Id, "2025-03-01", (producto.Id, 1));

        foreach (var f in new[] { enero1, enero2, febrero, cancelada, fueraDeRango })
            await _datos.EmitirAsync(f.Id, serie);
        await _http.EnviarAsync($"/api/facturas/{cancelada.Id}/cancelar", new { motivo = "Prueba" });

        var ventas = await _http.GetFromJsonAsync<List<VentaDto>>(
            "/api/reportes/ventas?desde=2025-01-01&hasta=2025-02-28", ApiFixture.Json);

        var delCliente = ventas!.Where(v => v.ClienteId == cliente.Id).ToList();
        Assert.Equal(2, delCliente.Count);
        Assert.Equal((1, 2, 348m), (delCliente[0].Mes, delCliente[0].Facturas, delCliente[0].Total));
        Assert.Equal((2, 1, 116m), (delCliente[1].Mes, delCliente[1].Facturas, delCliente[1].Total));
    }

    [Fact]
    public async Task Rango_invertido_devuelve_422()
    {
        var r = await _http.GetAsync("/api/reportes/ventas?desde=2025-02-01&hasta=2025-01-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode);
    }
}
