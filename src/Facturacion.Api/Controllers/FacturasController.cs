using Facturacion.Api.Contratos;
using Facturacion.Api.Errores;
using Facturacion.Domain.Comun;
using Facturacion.Domain.Facturas;
using Facturacion.Domain.Productos;
using Facturacion.Infrastructure.Datos;
using Facturacion.Infrastructure.Folios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Api.Controllers;

[ApiController]
[Route("api/facturas")]
[Produces("application/json")]
public sealed class FacturasController(
    FacturacionDbContext db,
    IGeneradorFolios folios,
    TimeProvider reloj) : ControllerBase
{
    private const string SeriePredeterminada = "A";

    /// <summary>Lista facturas con paginación y filtros opcionales.</summary>
    [HttpGet]
    public async Task<Pagina<FacturaResumen>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] EstadoFactura? estado,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        pagina = Math.Max(pagina, 1);
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 100);

        var consulta = db.Facturas.AsNoTracking();
        if (clienteId is not null) consulta = consulta.Where(f => f.ClienteId == clienteId);
        if (estado is not null) consulta = consulta.Where(f => f.Estado == estado);
        if (desde is not null) consulta = consulta.Where(f => f.Fecha >= desde);
        if (hasta is not null) consulta = consulta.Where(f => f.Fecha <= hasta);

        var total = await consulta.CountAsync(ct);
        var elementos = await consulta
            .OrderByDescending(f => f.Fecha).ThenByDescending(f => f.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Join(db.Clientes, f => f.ClienteId, c => c.Id, (f, c) => new FacturaResumen(
                f.Id, f.ClienteId, c.RazonSocial, f.Fecha, f.Estado, f.Serie, f.Folio, f.Total))
            .ToListAsync(ct);

        return new Pagina<FacturaResumen>(elementos, pagina, tamanoPagina, total);
    }

    [HttpGet("{id:int}")]
    public async Task<FacturaRespuesta> Obtener(int id, CancellationToken ct) =>
        FacturaRespuesta.Desde(await Buscar(id, ct));

    /// <summary>Crea una factura en borrador. Los totales se calculan en el servidor.</summary>
    [HttpPost]
    [ProducesResponseType<FacturaRespuesta>(StatusCodes.Status201Created)]
    public async Task<ActionResult<FacturaRespuesta>> Crear(CrearFacturaSolicitud solicitud, CancellationToken ct)
    {
        var cliente = await db.Clientes.SingleOrDefaultAsync(c => c.Id == solicitud.ClienteId, ct)
            ?? throw new ReglaDeNegocioException($"No existe el cliente {solicitud.ClienteId}.");

        var factura = new Factura(cliente, solicitud.Fecha);
        await AgregarPartidas(factura, solicitud.Partidas, ct);

        db.Facturas.Add(factura);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { id = factura.Id }, FacturaRespuesta.Desde(factura));
    }

    /// <summary>Reemplaza fecha y partidas de un borrador.</summary>
    [HttpPut("{id:int}")]
    public async Task<FacturaRespuesta> Actualizar(int id, ActualizarFacturaSolicitud solicitud, CancellationToken ct)
    {
        var factura = await Buscar(id, ct);
        factura.CambiarFecha(solicitud.Fecha);
        foreach (var partida in factura.Partidas.ToList())
            factura.QuitarPartida(partida);
        await AgregarPartidas(factura, solicitud.Partidas, ct);

        await db.SaveChangesAsync(ct);
        return FacturaRespuesta.Desde(factura);
    }

    /// <summary>Emite un borrador: le asigna el siguiente folio de la serie (por omisión "A").</summary>
    [HttpPost("{id:int}/emitir")]
    public async Task<FacturaRespuesta> Emitir(
        int id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] EmitirFacturaSolicitud? solicitud,
        CancellationToken ct)
    {
        var serie = string.IsNullOrWhiteSpace(solicitud?.Serie) ? SeriePredeterminada : solicitud.Serie;

        // Con reintentos de conexión activos, una transacción propia debe ir dentro de la estrategia de ejecución.
        var estrategia = db.Database.CreateExecutionStrategy();
        var factura = await estrategia.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaccion = await db.Database.BeginTransactionAsync(ct);

            var factura = await Buscar(id, ct);
            if (factura.Estado != EstadoFactura.Borrador)
                throw new ReglaDeNegocioException("Solo se puede emitir una factura en borrador.");

            var folio = await folios.SiguienteAsync(serie, ct);
            factura.Emitir(serie, folio, reloj.GetUtcNow().UtcDateTime);

            await db.SaveChangesAsync(ct);
            await transaccion.CommitAsync(ct);
            return factura;
        });

        return FacturaRespuesta.Desde(factura);
    }

    [HttpPost("{id:int}/cancelar")]
    public async Task<FacturaRespuesta> Cancelar(int id, CancelarFacturaSolicitud solicitud, CancellationToken ct)
    {
        var factura = await Buscar(id, ct);
        factura.Cancelar(solicitud.Motivo, reloj.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        return FacturaRespuesta.Desde(factura);
    }

    private async Task<Factura> Buscar(int id, CancellationToken ct) =>
        await db.Facturas.Include(f => f.Partidas).SingleOrDefaultAsync(f => f.Id == id, ct)
        ?? throw new NoEncontradoException($"No existe la factura {id}.");

    private async Task AgregarPartidas(Factura factura, IReadOnlyList<PartidaSolicitud> partidas, CancellationToken ct)
    {
        var ids = partidas.Select(p => p.ProductoId).Distinct().ToList();
        var productos = await db.Productos.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        foreach (var partida in partidas)
        {
            if (!productos.TryGetValue(partida.ProductoId, out Producto? producto))
                throw new ReglaDeNegocioException($"No existe el producto {partida.ProductoId}.");
            factura.AgregarPartida(producto, partida.Cantidad);
        }
    }
}
