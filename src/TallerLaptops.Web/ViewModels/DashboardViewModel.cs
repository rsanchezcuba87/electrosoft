using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.ViewModels;

public class DashboardViewModel
{
    public int Anio { get; init; }
    public int Mes { get; init; }

    public required ResumenMensual ResumenMes { get; init; }
    public required List<ResumenMensual> Historico { get; init; }

    public int LaptopsDisponibles { get; init; }
    public int LaptopsEnReparacion { get; init; }

    /// <summary>Dinero invertido en laptops que aún no se venden (compra + reparaciones).</summary>
    public decimal CapitalInvertido { get; init; }

    /// <summary>Ganancia esperada si se vende todo el inventario al precio sugerido.</summary>
    public decimal GananciaPotencial { get; init; }

    public int ServiciosPendientes { get; init; }

    public required List<GarantiaFila> GarantiasPorVencer { get; init; }

    /// <summary>Laptops disponibles que llevan mucho tiempo sin venderse.</summary>
    public required List<Laptop> StockEstancado { get; init; }

    public const int DiasStockEstancado = 60;
}
