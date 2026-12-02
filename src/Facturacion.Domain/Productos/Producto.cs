using Facturacion.Domain.Comun;

namespace Facturacion.Domain.Productos;

public sealed class Producto : Entidad
{
    public string Clave { get; private set; } = null!;
    public string Descripcion { get; private set; } = null!;
    public decimal PrecioUnitario { get; private set; }
    public TasaIva TasaIva { get; private set; }
    public bool Activo { get; private set; } = true;

    private Producto() { }

    public Producto(string clave, string descripcion, decimal precioUnitario, TasaIva tasaIva)
    {
        Actualizar(clave, descripcion, precioUnitario, tasaIva);
    }

    public void Actualizar(string clave, string descripcion, decimal precioUnitario, TasaIva tasaIva)
    {
        if (string.IsNullOrWhiteSpace(clave))
            throw new ReglaDeNegocioException("La clave del producto es obligatoria.");
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ReglaDeNegocioException("La descripción del producto es obligatoria.");
        if (precioUnitario <= 0)
            throw new ReglaDeNegocioException("El precio unitario debe ser mayor que cero.");
        if (!Enum.IsDefined(tasaIva))
            throw new ReglaDeNegocioException("La tasa de IVA no es válida.");

        Clave = clave.Trim().ToUpperInvariant();
        Descripcion = descripcion.Trim();
        PrecioUnitario = Dinero.Redondear(precioUnitario);
        TasaIva = tasaIva;
    }

    public void DarDeBaja() => Activo = false;
}
