namespace Facturacion.Domain.Comun;

/// <summary>
/// Redondeo monetario único para toda la solución: 2 decimales, mitad hacia arriba.
/// </summary>
public static class Dinero
{
    public static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
