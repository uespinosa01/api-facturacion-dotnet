using System.Text.Json.Serialization;
using Facturacion.Api.Errores;
using Facturacion.Infrastructure;
using Facturacion.Infrastructure.Datos;
using Facturacion.Infrastructure.Folios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("Facturacion")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'Facturacion'.");

builder.Services.AddInfraestructura(cadenaConexion);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErrores>();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((documento, _, _) =>
{
    documento.Info.Title = "API de facturación";
    documento.Info.Description = "Clientes, productos y facturas con cálculo de IVA, folios y reporte de ventas.";
    return Task.CompletedTask;
}));

var app = builder.Build();

app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/openapi/v1.json", "API de facturación");
    o.RoutePrefix = "swagger";
});

if (app.Configuration.GetValue<bool>("BaseDeDatos:AplicarMigraciones"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FacturacionDbContext>();
    await db.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("BaseDeDatos:CargarDatosDeEjemplo"))
        await DatosDeEjemplo.CargarAsync(db, scope.ServiceProvider.GetRequiredService<IGeneradorFolios>());
}

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

/// <summary>Expuesto para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
