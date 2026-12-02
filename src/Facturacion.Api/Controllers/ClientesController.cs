using Facturacion.Api.Contratos;
using Facturacion.Api.Errores;
using Facturacion.Domain.Clientes;
using Facturacion.Infrastructure.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public sealed class ClientesController(FacturacionDbContext db) : ControllerBase
{
    /// <summary>Lista los clientes activos. Permite buscar por RFC o razón social.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<ClienteRespuesta>> Listar([FromQuery] string? buscar, CancellationToken ct)
    {
        var consulta = db.Clientes.AsNoTracking().Where(c => c.Activo);
        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(c => c.Rfc.Contains(buscar) || c.RazonSocial.Contains(buscar));

        var clientes = await consulta.OrderBy(c => c.RazonSocial).Take(100).ToListAsync(ct);
        return clientes.Select(ClienteRespuesta.Desde).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ClienteRespuesta> Obtener(int id, CancellationToken ct) =>
        ClienteRespuesta.Desde(await Buscar(id, ct));

    [HttpPost]
    [ProducesResponseType<ClienteRespuesta>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClienteRespuesta>> Crear(ClienteSolicitud solicitud, CancellationToken ct)
    {
        var cliente = new Cliente(solicitud.Rfc, solicitud.RazonSocial, solicitud.RegimenFiscal, solicitud.CodigoPostal, solicitud.Correo);
        await ValidarRfcLibre(cliente.Rfc, idActual: null, ct);

        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { id = cliente.Id }, ClienteRespuesta.Desde(cliente));
    }

    [HttpPut("{id:int}")]
    public async Task<ClienteRespuesta> Actualizar(int id, ClienteSolicitud solicitud, CancellationToken ct)
    {
        var cliente = await Buscar(id, ct);
        cliente.Actualizar(solicitud.Rfc, solicitud.RazonSocial, solicitud.RegimenFiscal, solicitud.CodigoPostal, solicitud.Correo);
        await ValidarRfcLibre(cliente.Rfc, id, ct);

        await db.SaveChangesAsync(ct);
        return ClienteRespuesta.Desde(cliente);
    }

    /// <summary>Baja lógica: el cliente deja de listarse, pero sus facturas se conservan.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken ct)
    {
        var cliente = await Buscar(id, ct);
        cliente.DarDeBaja();
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Cliente> Buscar(int id, CancellationToken ct) =>
        await db.Clientes.SingleOrDefaultAsync(c => c.Id == id && c.Activo, ct)
        ?? throw new NoEncontradoException($"No existe el cliente {id}.");

    private async Task ValidarRfcLibre(string rfc, int? idActual, CancellationToken ct)
    {
        if (await db.Clientes.AnyAsync(c => c.Rfc == rfc && c.Id != idActual, ct))
            throw new ConflictoException($"Ya existe un cliente con el RFC {rfc}.");
    }
}
