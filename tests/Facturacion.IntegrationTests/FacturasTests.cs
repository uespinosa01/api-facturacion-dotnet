using System.Net;
using System.Net.Http.Json;

namespace Facturacion.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public sealed class FacturasTests(ApiFixture api)
{
    private readonly HttpClient _http = api.Cliente;
    private readonly Datos _datos = new(api.Cliente);

    [Fact]
    public async Task Flujo_completo_borrador_emision_y_cancelacion()
    {
        var cliente = await _datos.ClienteAsync();
        var servicio = await _datos.ProductoAsync(100m, "General16");
        var libro = await _datos.ProductoAsync(250.50m, "Exento");
        var serie = Datos.SerieUnica();

        var borrador = await _datos.BorradorAsync(cliente.Id, "2026-11-15", (servicio.Id, 3), (libro.Id, 1));
        Assert.Equal("Borrador", borrador.Estado);
        Assert.Equal(550.50m, borrador.Subtotal);
        Assert.Equal(48.00m, borrador.Iva);
        Assert.Equal(598.50m, borrador.Total);

        var emitida = await _datos.EmitirAsync(borrador.Id, serie);
        Assert.Equal("Emitida", emitida.Estado);
        Assert.Equal(serie, emitida.Serie);
        Assert.Equal(1, emitida.Folio);

        var r = await _http.EnviarAsync($"/api/facturas/{borrador.Id}/cancelar", new { motivo = "Datos incorrectos" });
        var cancelada = await r.LeerAsync<FacturaDto>();
        Assert.Equal("Cancelada", cancelada.Estado);
        Assert.Equal(1, cancelada.Folio);

        // Lo guardado en la base coincide con lo devuelto.
        var leida = await _http.GetFromJsonAsync<FacturaDto>($"/api/facturas/{borrador.Id}", ApiFixture.Json);
        Assert.Equal("Cancelada", leida!.Estado);
        Assert.Equal(2, leida.Partidas.Count);
        Assert.Equal(598.50m, leida.Total);
    }

    [Fact]
    public async Task Emisiones_simultaneas_reciben_folios_consecutivos_sin_repetir()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(10m);
        var serie = Datos.SerieUnica();
        var borradores = new List<FacturaDto>();
        for (var i = 0; i < 10; i++)
            borradores.Add(await _datos.BorradorAsync(cliente.Id, "2026-11-01", (producto.Id, 1)));

        var emitidas = await Task.WhenAll(borradores.Select(b => _datos.EmitirAsync(b.Id, serie)));

        Assert.Equal(Enumerable.Range(1, 10), emitidas.Select(f => f.Folio!.Value).Order());
    }

    [Fact]
    public async Task Un_borrador_se_puede_reemplazar_pero_una_emitida_no()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(100m);
        var factura = await _datos.BorradorAsync(cliente.Id, "2026-11-01", (producto.Id, 1));

        var r = await _http.PutAsJsonAsync($"/api/facturas/{factura.Id}",
            new { fecha = "2026-11-02", partidas = new[] { new { productoId = producto.Id, cantidad = 4 } } }, ApiFixture.Json);
        var editada = await r.LeerAsync<FacturaDto>();
        Assert.Single(editada.Partidas);
        Assert.Equal(464m, editada.Total);

        await _datos.EmitirAsync(factura.Id, Datos.SerieUnica());
        r = await _http.PutAsJsonAsync($"/api/facturas/{factura.Id}",
            new { fecha = "2026-11-03", partidas = new[] { new { productoId = producto.Id, cantidad = 1 } } }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode);
    }

    [Fact]
    public async Task Emitir_dos_veces_devuelve_422()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(100m);
        var factura = await _datos.BorradorAsync(cliente.Id, "2026-11-01", (producto.Id, 1));
        await _datos.EmitirAsync(factura.Id, "A");

        var r = await _http.EnviarAsync($"/api/facturas/{factura.Id}/emitir", new { serie = "A" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode);
        Assert.Contains("borrador", (await r.LeerAsync<ErrorDto>()).Detail);
    }

    [Fact]
    public async Task Producto_inexistente_en_partida_devuelve_422()
    {
        var cliente = await _datos.ClienteAsync();

        var r = await _http.EnviarAsync("/api/facturas", new
        {
            clienteId = cliente.Id, fecha = "2026-11-01",
            partidas = new[] { new { productoId = 999_999, cantidad = 1 } },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode);
    }

    [Fact]
    public async Task Factura_inexistente_devuelve_404()
    {
        var r = await _http.GetAsync("/api/facturas/999999");

        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }

    [Fact]
    public async Task Lista_paginada_filtra_por_cliente()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(10m);
        for (var i = 0; i < 3; i++)
            await _datos.BorradorAsync(cliente.Id, "2026-10-01", (producto.Id, 1));

        var pagina = await _http.GetFromJsonAsync<PaginaDto<FacturaDto>>(
            $"/api/facturas?clienteId={cliente.Id}&tamanoPagina=2", ApiFixture.Json);

        Assert.Equal(3, pagina!.Total);
        Assert.Equal(2, pagina.Elementos.Count);
    }
}
