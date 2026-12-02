namespace Facturacion.Domain.Productos;

public enum TasaIva
{
    Exento = 0,
    Frontera8 = 8,
    General16 = 16,
}

public static class TasaIvaExtensions
{
    public static decimal ComoFactor(this TasaIva tasa) => (int)tasa / 100m;
}
