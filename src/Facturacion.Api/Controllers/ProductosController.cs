using Facturacion.Api.Contratos;
using Facturacion.Api.Errores;
using Facturacion.Domain.Productos;
using Facturacion.Infrastructure.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Api.Controllers;

[ApiController]
[Route("api/productos")]
[Produces("application/json")]
public sealed class ProductosController(FacturacionDbContext db) : ControllerBase
{
    /// <summary>Lista los productos activos. Permite buscar por clave o descripción.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<ProductoRespuesta>> Listar([FromQuery] string? buscar, CancellationToken ct)
    {
        var consulta = db.Productos.AsNoTracking().Where(p => p.Activo);
        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(p => p.Clave.Contains(buscar) || p.Descripcion.Contains(buscar));

        var productos = await consulta.OrderBy(p => p.Clave).Take(100).ToListAsync(ct);
        return productos.Select(ProductoRespuesta.Desde).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ProductoRespuesta> Obtener(int id, CancellationToken ct) =>
        ProductoRespuesta.Desde(await Buscar(id, ct));

    [HttpPost]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductoRespuesta>> Crear(ProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = new Producto(solicitud.Clave, solicitud.Descripcion, solicitud.PrecioUnitario, solicitud.TasaIva);
        await ValidarClaveLibre(producto.Clave, idActual: null, ct);

        db.Productos.Add(producto);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { id = producto.Id }, ProductoRespuesta.Desde(producto));
    }

    [HttpPut("{id:int}")]
    public async Task<ProductoRespuesta> Actualizar(int id, ProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = await Buscar(id, ct);
        producto.Actualizar(solicitud.Clave, solicitud.Descripcion, solicitud.PrecioUnitario, solicitud.TasaIva);
        await ValidarClaveLibre(producto.Clave, id, ct);

        await db.SaveChangesAsync(ct);
        return ProductoRespuesta.Desde(producto);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken ct)
    {
        var producto = await Buscar(id, ct);
        producto.DarDeBaja();
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Producto> Buscar(int id, CancellationToken ct) =>
        await db.Productos.SingleOrDefaultAsync(p => p.Id == id && p.Activo, ct)
        ?? throw new NoEncontradoException($"No existe el producto {id}.");

    private async Task ValidarClaveLibre(string clave, int? idActual, CancellationToken ct)
    {
        if (await db.Productos.AnyAsync(p => p.Clave == clave && p.Id != idActual, ct))
            throw new ConflictoException($"Ya existe un producto con la clave {clave}.");
    }
}
