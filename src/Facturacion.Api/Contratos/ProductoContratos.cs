using System.ComponentModel.DataAnnotations;
using Facturacion.Domain.Productos;

namespace Facturacion.Api.Contratos;

/// <param name="TasaIva">Exento, Frontera8 o General16.</param>
public sealed record ProductoSolicitud(
    [Required, MaxLength(30)] string Clave,
    [Required, MaxLength(500)] string Descripcion,
    decimal PrecioUnitario,
    TasaIva TasaIva);

public sealed record ProductoRespuesta(int Id, string Clave, string Descripcion, decimal PrecioUnitario, TasaIva TasaIva)
{
    public static ProductoRespuesta Desde(Producto p) =>
        new(p.Id, p.Clave, p.Descripcion, p.PrecioUnitario, p.TasaIva);
}
