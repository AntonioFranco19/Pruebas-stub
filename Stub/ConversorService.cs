namespace Stub;

public class ConversorService 
{ private readonly IServicioBolsa _bolsa; 
    public ConversorService(IServicioBolsa bolsa) { _bolsa = bolsa; }

    public decimal ConvertirEurosADolares(decimal euros, int redondeo)
    {
        // Pide el dato a la dependencia (Input Indirecto)
        decimal precioDolar = _bolsa.ObtenerValorDolarActual(); // Lógica de negocio matemática
        return decimal.Round(euros / precioDolar, redondeo);
    }
}