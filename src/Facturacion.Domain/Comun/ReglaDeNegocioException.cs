namespace Facturacion.Domain.Comun;

/// <summary>
/// Se lanza cuando una operación viola una regla de negocio.
/// La API la traduce a una respuesta 422 con el mensaje para el usuario.
/// </summary>
public sealed class ReglaDeNegocioException(string mensaje) : Exception(mensaje);
