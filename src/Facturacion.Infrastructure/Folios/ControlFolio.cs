namespace Facturacion.Infrastructure.Folios;

/// <summary>Último folio usado por cada serie.</summary>
public sealed class ControlFolio
{
    public string Serie { get; private set; } = null!;
    public int UltimoFolio { get; private set; }
}
