using System.ComponentModel.DataAnnotations;
using Facturacion.Domain.Clientes;

namespace Facturacion.Api.Contratos;

public sealed record ClienteSolicitud(
    [Required] string Rfc,
    [Required, MaxLength(300)] string RazonSocial,
    [Required] string RegimenFiscal,
    [Required] string CodigoPostal,
    [EmailAddress, MaxLength(254)] string? Correo);

public sealed record ClienteRespuesta(
    int Id, string Rfc, string RazonSocial, string RegimenFiscal, string CodigoPostal, string? Correo)
{
    public static ClienteRespuesta Desde(Cliente c) =>
        new(c.Id, c.Rfc, c.RazonSocial, c.RegimenFiscal, c.CodigoPostal, c.Correo);
}
