using System.Text.RegularExpressions;
using Facturacion.Domain.Comun;

namespace Facturacion.Domain.Clientes;

public sealed partial class Cliente : Entidad
{
    public string Rfc { get; private set; } = null!;
    public string RazonSocial { get; private set; } = null!;
    public string RegimenFiscal { get; private set; } = null!;
    public string CodigoPostal { get; private set; } = null!;
    public string? Correo { get; private set; }
    public bool Activo { get; private set; } = true;

    private Cliente() { }

    public Cliente(string rfc, string razonSocial, string regimenFiscal, string codigoPostal, string? correo = null)
    {
        Actualizar(rfc, razonSocial, regimenFiscal, codigoPostal, correo);
    }

    public void Actualizar(string rfc, string razonSocial, string regimenFiscal, string codigoPostal, string? correo)
    {
        rfc = (rfc ?? string.Empty).Trim().ToUpperInvariant();
        if (!RfcValido().IsMatch(rfc))
            throw new ReglaDeNegocioException("El RFC no tiene un formato válido.");
        if (string.IsNullOrWhiteSpace(razonSocial))
            throw new ReglaDeNegocioException("La razón social es obligatoria.");
        if (!RegimenValido().IsMatch(regimenFiscal ?? string.Empty))
            throw new ReglaDeNegocioException("El régimen fiscal debe ser una clave de 3 dígitos del catálogo del SAT.");
        if (!CodigoPostalValido().IsMatch(codigoPostal ?? string.Empty))
            throw new ReglaDeNegocioException("El código postal debe tener 5 dígitos.");

        Rfc = rfc;
        RazonSocial = razonSocial.Trim();
        RegimenFiscal = regimenFiscal!;
        CodigoPostal = codigoPostal!;
        Correo = string.IsNullOrWhiteSpace(correo) ? null : correo.Trim();
    }

    /// <summary>Baja lógica: el cliente deja de aparecer, pero sus facturas se conservan.</summary>
    public void DarDeBaja() => Activo = false;

    // Persona moral: 3 letras; persona física: 4 letras. Después fecha AAMMDD y homoclave.
    [GeneratedRegex("^[A-ZÑ&]{3,4}[0-9]{6}[A-Z0-9]{3}$")]
    private static partial Regex RfcValido();

    [GeneratedRegex("^[0-9]{3}$")]
    private static partial Regex RegimenValido();

    [GeneratedRegex("^[0-9]{5}$")]
    private static partial Regex CodigoPostalValido();
}
