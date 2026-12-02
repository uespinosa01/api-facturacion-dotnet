using System.Net;
using System.Net.Http.Json;

namespace Facturacion.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public sealed class CatalogosTests(ApiFixture api)
{
    private readonly HttpClient _http = api.Cliente;
    private readonly Datos _datos = new(api.Cliente);

    [Fact]
    public async Task Rfc_duplicado_devuelve_409()
    {
        var cliente = await _datos.ClienteAsync();

        var r = await _http.EnviarAsync("/api/clientes", new
        {
            rfc = cliente.Rfc, razonSocial = "Otro", regimenFiscal = "601", codigoPostal = "01000",
        });

        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
    }

    [Fact]
    public async Task Rfc_invalido_devuelve_422_con_mensaje()
    {
        var r = await _http.EnviarAsync("/api/clientes", new
        {
            rfc = "NO-ES-RFC", razonSocial = "Cliente", regimenFiscal = "601", codigoPostal = "01000",
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode);
        Assert.Contains("RFC", (await r.LeerAsync<ErrorDto>()).Detail);
    }

    [Fact]
    public async Task Campos_obligatorios_faltantes_devuelven_400()
    {
        var r = await _http.EnviarAsync("/api/clientes", new { razonSocial = "Sin RFC" });

        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }

    [Fact]
    public async Task Baja_logica_oculta_al_cliente_pero_conserva_sus_facturas()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(10m);
        var factura = await _datos.BorradorAsync(cliente.Id, "2026-11-01", (producto.Id, 1));

        var r = await _http.DeleteAsync($"/api/clientes/{cliente.Id}");
        Assert.Equal(HttpStatusCode.NoContent, r.StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync($"/api/clientes/{cliente.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _http.GetAsync($"/api/facturas/{factura.Id}")).StatusCode);
    }

    [Fact]
    public async Task Cambiar_precio_del_producto_no_altera_facturas_existentes()
    {
        var cliente = await _datos.ClienteAsync();
        var producto = await _datos.ProductoAsync(100m);
        var factura = await _datos.BorradorAsync(cliente.Id, "2026-11-01", (producto.Id, 1));

        await _http.PutAsJsonAsync($"/api/productos/{producto.Id}", new
        {
            clave = producto.Clave, descripcion = "Nuevo precio", precioUnitario = 999m, tasaIva = "General16",
        }, ApiFixture.Json);

        var leida = await _http.GetFromJsonAsync<FacturaDto>($"/api/facturas/{factura.Id}", ApiFixture.Json);
        Assert.Equal(116m, leida!.Total);
    }
}
