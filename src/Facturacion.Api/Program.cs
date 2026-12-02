using System.Text.Json.Serialization;
using Facturacion.Api.Errores;
using Facturacion.Infrastructure;
using Facturacion.Infrastructure.Datos;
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
builder.Services.AddOpenApi();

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
    await scope.ServiceProvider.GetRequiredService<FacturacionDbContext>().Database.MigrateAsync();
}

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

/// <summary>Expuesto para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
