using TallerLaptops.Web.Services.ReglasNegocio;


namespace TallerLaptops.Web.ViewModels;

/// <summary>Una garantía en el listado: puede venir de una venta o de un servicio de reparación.</summary>
public class GarantiaFila
{
    public required string Tipo { get; init; }  // "Venta" o "Servicio"
    public int Id { get; init; }
    public required string Cliente { get; init; }
    public string? Telefono { get; init; }
    public required string Equipo { get; init; }
    public DateTime Inicio { get; init; }
    public int Dias { get; init; }
    public DateTime Fin { get; init; }
    public EstadoGarantia Estado { get; init; }
    public int DiasRestantes { get; init; }
    public int Reclamos { get; init; }
}
