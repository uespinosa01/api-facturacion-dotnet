using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;

namespace Facturacion.IntegrationTests;

/// <summary>
/// Levanta un SQL Server real en Docker (Testcontainers) y la API en memoria apuntando a él.
/// Se comparte entre todas las pruebas de la colección; cada prueba crea sus propios datos.
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    private WebApplicationFactory<Program> _fabrica = null!;

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public HttpClient Cliente { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();
        var cadena = _sql.GetConnectionString().Replace("Database=master", "Database=FacturacionPruebas");

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:Facturacion", cadena);
            b.UseSetting("BaseDeDatos:AplicarMigraciones", "true");
        });
        Cliente = _fabrica.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Cliente.Dispose();
        await _fabrica.DisposeAsync();
        await _sql.DisposeAsync();
    }
}

[CollectionDefinition(Nombre)]
public sealed class ColeccionApi : ICollectionFixture<ApiFixture>
{
    public const string Nombre = "API con SQL Server";
}

internal static class HttpExtensiones
{
    public static async Task<T> LeerAsync<T>(this HttpResponseMessage respuesta) =>
        (await respuesta.Content.ReadFromJsonAsync<T>(ApiFixture.Json))!;

    public static Task<HttpResponseMessage> EnviarAsync(this HttpClient cliente, string url, object cuerpo) =>
        cliente.PostAsJsonAsync(url, cuerpo, ApiFixture.Json);
}
