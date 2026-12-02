using Facturacion.Domain.Comun;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Facturacion.Api.Errores;

/// <summary>
/// Convierte las excepciones en respuestas ProblemDetails:
/// reglas de negocio → 422, recurso inexistente → 404, conflicto → 409.
/// </summary>
internal sealed class ManejadorErrores(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (estado, titulo) = exception switch
        {
            ReglaDeNegocioException => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio"),
            NoEncontradoException => (StatusCodes.Status404NotFound, "No encontrado"),
            ConflictoException => (StatusCodes.Status409Conflict, "Conflicto"),
            _ => (0, string.Empty),
        };
        if (estado == 0)
            return false;

        context.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = estado, Title = titulo, Detail = exception.Message },
        });
    }
}

public sealed class NoEncontradoException(string mensaje) : Exception(mensaje);

public sealed class ConflictoException(string mensaje) : Exception(mensaje);
