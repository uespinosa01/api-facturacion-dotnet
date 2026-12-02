using Facturacion.Domain.Clientes;
using Facturacion.Domain.Comun;
using Facturacion.Domain.Productos;

namespace Facturacion.Domain.Facturas;

public sealed class Factura : Entidad
{
    public const int MaximoPartidas = 200;

    private readonly List<Partida> _partidas = [];

    public int ClienteId { get; private set; }
    public DateOnly Fecha { get; private set; }
    public EstadoFactura Estado { get; private set; } = EstadoFactura.Borrador;
    public string? Serie { get; private set; }
    public int? Folio { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Iva { get; private set; }
    public decimal Total { get; private set; }
    public DateTime? FechaEmision { get; private set; }
    public DateTime? FechaCancelacion { get; private set; }
    public string? MotivoCancelacion { get; private set; }

    public IReadOnlyCollection<Partida> Partidas => _partidas.AsReadOnly();

    private Factura() { }

    public Factura(Cliente cliente, DateOnly fecha)
    {
        if (!cliente.Activo)
            throw new ReglaDeNegocioException("No se puede facturar a un cliente dado de baja.");
        ClienteId = cliente.Id;
        Fecha = fecha;
    }

    public Partida AgregarPartida(Producto producto, decimal cantidad)
    {
        ValidarEditable();
        if (_partidas.Count >= MaximoPartidas)
            throw new ReglaDeNegocioException($"Una factura admite como máximo {MaximoPartidas} partidas.");

        var partida = new Partida(producto, cantidad);
        _partidas.Add(partida);
        RecalcularTotales();
        return partida;
    }

    public void CambiarCantidad(Partida partida, decimal cantidad)
    {
        ValidarEditable();
        ValidarPertenece(partida);
        partida.CambiarCantidad(cantidad);
        RecalcularTotales();
    }

    public void QuitarPartida(Partida partida)
    {
        ValidarEditable();
        ValidarPertenece(partida);
        _partidas.Remove(partida);
        RecalcularTotales();
    }

    public void CambiarFecha(DateOnly fecha)
    {
        ValidarEditable();
        Fecha = fecha;
    }

    /// <summary>
    /// Pasa la factura de Borrador a Emitida y le asigna serie y folio.
    /// El folio consecutivo lo calcula quien llama (la capa de datos), dentro de una transacción.
    /// </summary>
    public void Emitir(string serie, int folio, DateTime fechaEmisionUtc)
    {
        if (Estado != EstadoFactura.Borrador)
            throw new ReglaDeNegocioException("Solo se puede emitir una factura en borrador.");
        if (_partidas.Count == 0)
            throw new ReglaDeNegocioException("No se puede emitir una factura sin partidas.");
        if (string.IsNullOrWhiteSpace(serie))
            throw new ReglaDeNegocioException("La serie es obligatoria.");
        if (folio <= 0)
            throw new ReglaDeNegocioException("El folio debe ser mayor que cero.");

        Serie = serie.Trim().ToUpperInvariant();
        Folio = folio;
        FechaEmision = fechaEmisionUtc;
        Estado = EstadoFactura.Emitida;
    }

    public void Cancelar(string motivo, DateTime fechaCancelacionUtc)
    {
        if (Estado != EstadoFactura.Emitida)
            throw new ReglaDeNegocioException("Solo se puede cancelar una factura emitida.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaDeNegocioException("El motivo de cancelación es obligatorio.");

        MotivoCancelacion = motivo.Trim();
        FechaCancelacion = fechaCancelacionUtc;
        Estado = EstadoFactura.Cancelada;
    }

    private void RecalcularTotales()
    {
        Subtotal = _partidas.Sum(p => p.Importe);
        Iva = _partidas.Sum(p => p.Iva);
        Total = Subtotal + Iva;
    }

    private void ValidarEditable()
    {
        if (Estado != EstadoFactura.Borrador)
            throw new ReglaDeNegocioException("Solo se puede modificar una factura en borrador.");
    }

    private void ValidarPertenece(Partida partida)
    {
        if (!_partidas.Contains(partida))
            throw new ReglaDeNegocioException("La partida no pertenece a esta factura.");
    }
}
