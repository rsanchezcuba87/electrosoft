using System.Globalization;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services;

namespace TallerLaptops.Web.Helpers;

/// <summary>Textos y clases CSS para mostrar estados y valores en las vistas.</summary>
public static class Ui
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-MX");

    public static string Moneda(decimal valor) => valor.ToString("C", Cultura);
    public static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Cultura);
    public static string Fecha(DateTime? fecha) => fecha is { } f ? Fecha(f) : "—";

    public static string ClaseGanancia(decimal valor) => valor >= 0 ? "text-success" : "text-danger";

    public static string Texto(EstadoLaptop e) => e switch
    {
        EstadoLaptop.EnReparacion => "En reparación",
        EstadoLaptop.Disponible => "Disponible",
        EstadoLaptop.Vendida => "Vendida",
        _ => e.ToString()
    };

    public static string Badge(EstadoLaptop e) => e switch
    {
        EstadoLaptop.EnReparacion => "text-bg-warning",
        EstadoLaptop.Disponible => "text-bg-success",
        _ => "text-bg-secondary"
    };

    public static string Texto(EstadoServicio e) => e switch
    {
        EstadoServicio.Recibido => "Recibido",
        EstadoServicio.EnProceso => "En proceso",
        EstadoServicio.Listo => "Listo para entregar",
        EstadoServicio.Entregado => "Entregado",
        _ => e.ToString()
    };

    public static string Badge(EstadoServicio e) => e switch
    {
        EstadoServicio.Recibido => "text-bg-info",
        EstadoServicio.EnProceso => "text-bg-warning",
        EstadoServicio.Listo => "text-bg-primary",
        _ => "text-bg-secondary"
    };

    public static string Texto(EstadoGarantia e) => e switch
    {
        EstadoGarantia.Vigente => "Vigente",
        EstadoGarantia.PorVencer => "Por vencer",
        EstadoGarantia.Vencida => "Vencida",
        _ => e.ToString()
    };

    public static string Badge(EstadoGarantia e) => e switch
    {
        EstadoGarantia.Vigente => "text-bg-success",
        EstadoGarantia.PorVencer => "text-bg-warning",
        _ => "text-bg-danger"
    };
}
